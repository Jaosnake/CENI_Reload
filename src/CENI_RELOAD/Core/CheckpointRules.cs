using System;
using System.Collections.Generic;
using Jaosnake.CeniReload.Model;
using RoR2;
using UnityEngine.Networking;

namespace Jaosnake.CeniReload.Core
{
    // The game serializes a rule book as one byte per rule, by position, so installing or removing
    // a content mod breaks or silently shifts it. Choice names survive those changes.
    internal static class CheckpointRules
    {
        internal static List<string> Capture(RuleBook book)
        {
            var names = new List<string>();
            if (book == null) return names;
            for (int i = 0; i < RuleCatalog.ruleCount; i++) names.Add(book.GetRuleChoice(i).globalName);
            return names;
        }

        // Returns null when the saved rules cannot be read; the lobby rules are used then.
        // A changed mod list never blocks a load, it only produces warnings.
        internal static RuleBook Restore(CheckpointSnapshot snapshot, CheckpointValidation result = null, RuleBook lobby = null)
        {
            if (snapshot.ruleChoices == null || snapshot.ruleChoices.Count == 0) return FromPositions(snapshot.ruleBookBase64);

            var book = new RuleBook();
            foreach (string name in snapshot.ruleChoices)
            {
                var choice = string.IsNullOrEmpty(name) ? null : RuleCatalog.FindChoiceDef(name);
                if (choice != null) { book.ApplyChoice(choice); continue; }
                if (IsDifficulty(name))
                {
                    result?.Add("CENIRELOAD_VALIDATE_DIFFICULTY", snapshot.difficultyName);
                    var rule = RuleCatalog.FindRuleDef("Difficulty");
                    if (lobby != null && rule != null) book.ApplyChoice(lobby.GetRuleChoice(rule));
                    continue;
                }
                string artifact = EnabledArtifact(name);
                if (artifact != null) result?.Add("CENIRELOAD_VALIDATE_ARTIFACT", artifact);
                // Anything else belongs to content that is gone, so there is nothing to apply.
            }
            return book;
        }

        internal static RuleChoiceDef FindDifficulty(string nameToken)
        {
            var rule = RuleCatalog.FindRuleDef("Difficulty");
            if (rule == null || string.IsNullOrEmpty(nameToken)) return null;
            return rule.choices.Find(c => DifficultyCatalog.GetDifficultyDef(c.difficultyIndex)?.nameToken == nameToken);
        }

        internal static bool IsDifficulty(string choiceName) =>
            choiceName != null && choiceName.StartsWith("Difficulty.", StringComparison.Ordinal);

        internal static string EnabledArtifact(string choiceName)
        {
            const string prefix = "Artifacts.", suffix = ".On";
            if (choiceName == null || choiceName.Length <= prefix.Length + suffix.Length ||
                !choiceName.StartsWith(prefix, StringComparison.Ordinal) || !choiceName.EndsWith(suffix, StringComparison.Ordinal)) return null;
            return choiceName.Substring(prefix.Length, choiceName.Length - prefix.Length - suffix.Length);
        }

        // Saves made before choice names were recorded: only trustworthy with the same rule count.
        private static RuleBook FromPositions(string base64)
        {
            if (string.IsNullOrEmpty(base64)) return null;
            try
            {
                byte[] bytes = Convert.FromBase64String(base64);
                if (bytes.Length != RuleCatalog.ruleCount) return null;
                var book = new RuleBook();
                book.Deserialize(new NetworkReader(bytes));
                for (int i = 0; i < bytes.Length; i++)
                    if (bytes[i] >= RuleCatalog.GetRuleDef(i).choices.Count) return null;
                return book;
            }
            catch
            {
                return null;
            }
        }
    }
}
