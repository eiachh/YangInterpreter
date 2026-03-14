using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using YangInterpreter;
using YangInterpreter.Statements.BaseStatements;

namespace InterpreterNUnitTester
{
    public class RoundTripTest
    {
        YangInterpreterTool Original;
        YangInterpreterTool Reparsed;

        [SetUp]
        public void Setup()
        {
            Original = YangInterpreterTool.Load("TestFiles/RoundTrip/RoundTripCorrect.yang");
            var yangOutput = Original.Root.ToString();
            Reparsed = YangInterpreterTool.Parse(yangOutput);
        }

        /// <summary>
        /// The round-trip output should parse without errors.
        /// </summary>
        [Test]
        public void RoundTrip_ReparsedModuleIsNotNull()
        {
            Assert.IsNotNull(Reparsed.Root);
        }

        /// <summary>
        /// Module name should survive the round-trip.
        /// </summary>
        [Test]
        public void RoundTrip_ModuleNamePreserved()
        {
            Assert.AreEqual(Original.Root.Argument, Reparsed.Root.Argument);
        }

        /// <summary>
        /// The total number of direct children should match after round-trip.
        /// </summary>
        [Test]
        public void RoundTrip_DirectChildCountMatches()
        {
            Assert.AreEqual(Original.Root.Elements().Count(), Reparsed.Root.Elements().Count());
        }

        /// <summary>
        /// The total number of all descendants should match after round-trip.
        /// </summary>
        [Test]
        public void RoundTrip_TotalDescendantCountMatches()
        {
            Assert.AreEqual(Original.Root.Descendants().Count(), Reparsed.Root.Descendants().Count());
        }

        /// <summary>
        /// Namespace and prefix should survive the round-trip.
        /// </summary>
        [Test]
        public void RoundTrip_NamespaceAndPrefixPreserved()
        {
            Assert.AreEqual(Original.Root.Namespace, Reparsed.Root.Namespace);
            Assert.AreEqual(Original.Root.Prefix, Reparsed.Root.Prefix);
        }

        /// <summary>
        /// Simple childless statement values should survive the round-trip.
        /// </summary>
        [Test]
        public void RoundTrip_ChildlessStatementValuesPreserved()
        {
            Assert.AreEqual(
                Original.Root.Elements("organization").Single().Argument,
                Reparsed.Root.Elements("organization").Single().Argument);
            Assert.AreEqual(
                Original.Root.Elements("contact").Single().Argument,
                Reparsed.Root.Elements("contact").Single().Argument);
            Assert.AreEqual(
                Original.Root.Elements("description").Single().Argument,
                Reparsed.Root.Elements("description").Single().Argument);
            Assert.AreEqual(
                Original.Root.Elements("reference").Single().Argument,
                Reparsed.Root.Elements("reference").Single().Argument);
        }

        /// <summary>
        /// Nested container structure should survive the round-trip.
        /// </summary>
        [Test]
        public void RoundTrip_ContainerStructurePreserved()
        {
            var origSystem = Original.Root.Elements("container").Single();
            var reparsedSystem = Reparsed.Root.Elements("container").Single();

            Assert.AreEqual("system", origSystem.Argument);
            Assert.AreEqual(origSystem.Argument, reparsedSystem.Argument);
            Assert.AreEqual(origSystem.Elements().Count(), reparsedSystem.Elements().Count());
        }

        /// <summary>
        /// Deeply nested statements (container > container > leaf) should survive.
        /// </summary>
        [Test]
        public void RoundTrip_DeepNestingPreserved()
        {
            var origLogging = Original.Root.Descendants("container").First(c => c.Argument == "logging");
            var reparsedLogging = Reparsed.Root.Descendants("container").First(c => c.Argument == "logging");

            Assert.AreEqual(origLogging.Elements().Count(), reparsedLogging.Elements().Count());

            var origEnabled = origLogging.Descendants("leaf").First(l => l.Argument == "enabled");
            var reparsedEnabled = reparsedLogging.Descendants("leaf").First(l => l.Argument == "enabled");
            Assert.AreEqual(origEnabled.Elements().Count(), reparsedEnabled.Elements().Count());
        }

        /// <summary>
        /// List statement with key and child leaves should survive.
        /// </summary>
        [Test]
        public void RoundTrip_ListStructurePreserved()
        {
            var origList = Original.Root.Descendants("list").First(l => l.Argument == "interface");
            var reparsedList = Reparsed.Root.Descendants("list").First(l => l.Argument == "interface");

            Assert.AreEqual(origList.Argument, reparsedList.Argument);
            Assert.AreEqual(origList.Elements().Count(), reparsedList.Elements().Count());

            Assert.AreEqual(
                origList.Elements("key").Single().Argument,
                reparsedList.Elements("key").Single().Argument);
        }

        /// <summary>
        /// Typedef with range restriction should survive.
        /// </summary>
        [Test]
        public void RoundTrip_TypedefPreserved()
        {
            var origTypedef = Original.Root.Elements("typedef").Single();
            var reparsedTypedef = Reparsed.Root.Elements("typedef").Single();

            Assert.AreEqual("percentage", origTypedef.Argument);
            Assert.AreEqual(origTypedef.Argument, reparsedTypedef.Argument);
            Assert.AreEqual(origTypedef.Elements().Count(), reparsedTypedef.Elements().Count());
        }

        /// <summary>
        /// Revision statement with children should survive.
        /// </summary>
        [Test]
        public void RoundTrip_RevisionPreserved()
        {
            var origRevision = Original.Root.Elements("revision").Single();
            var reparsedRevision = Reparsed.Root.Elements("revision").Single();

            Assert.AreEqual(origRevision.Argument, reparsedRevision.Argument);
            Assert.AreEqual(
                origRevision.Elements("description").Single().Argument,
                reparsedRevision.Elements("description").Single().Argument);
            Assert.AreEqual(
                origRevision.Elements("reference").Single().Argument,
                reparsedRevision.Elements("reference").Single().Argument);
        }

        /// <summary>
        /// Doing the round-trip twice should produce identical output.
        /// </summary>
        [Test]
        public void RoundTrip_DoubleRoundTripProducesIdenticalOutput()
        {
            var firstOutput = Original.Root.ToString();
            var secondOutput = Reparsed.Root.ToString();
            Assert.AreEqual(firstOutput, secondOutput);
        }

        /// <summary>
        /// Every descendant in the original tree should have a matching name and argument
        /// in the reparsed tree at the same position.
        /// </summary>
        [Test]
        public void RoundTrip_AllDescendantNamesAndArgumentsMatch()
        {
            var origDescendants = Original.Root.Descendants().ToList();
            var reparsedDescendants = Reparsed.Root.Descendants().ToList();

            Assert.AreEqual(origDescendants.Count, reparsedDescendants.Count,
                "Descendant count mismatch");

            for (int i = 0; i < origDescendants.Count; i++)
            {
                Assert.AreEqual(origDescendants[i].Name, reparsedDescendants[i].Name,
                    $"Name mismatch at descendant index {i}");
                Assert.AreEqual(origDescendants[i].Argument, reparsedDescendants[i].Argument,
                    $"Argument mismatch at descendant index {i}: {origDescendants[i].Name}");
            }
        }

        /// <summary>
        /// Compares the raw ToString() output against the original file line-by-line.
        /// After normalizing both sides (removing blank lines, yang-version, comments,
        /// and stripping cosmetic quotes around non-string values), every output line
        /// must match the corresponding input line. This ensures the writer does not
        /// lose any content — only known-acceptable cosmetic differences are tolerated.
        /// </summary>
        [Test]
        public void RoundTrip_NormalizedRawStringMatchesOriginalFile()
        {
            var originalText = File.ReadAllText("TestFiles/RoundTrip/RoundTripCorrect.yang");
            var outputText = Original.Root.ToString();

            var originalLines = NormalizeYangLines(originalText);
            var outputLines = NormalizeYangLines(outputText);

            Assert.AreEqual(originalLines.Count, outputLines.Count,
                $"Line count mismatch after normalization.{Environment.NewLine}" +
                $"Original ({originalLines.Count} lines) vs Output ({outputLines.Count} lines).{Environment.NewLine}" +
                $"Original lines:{Environment.NewLine}{string.Join(Environment.NewLine, originalLines)}{Environment.NewLine}" +
                $"Output lines:{Environment.NewLine}{string.Join(Environment.NewLine, outputLines)}");

            for (int i = 0; i < originalLines.Count; i++)
            {
                Assert.AreEqual(originalLines[i], outputLines[i],
                    $"Line mismatch at normalized line {i + 1}");
            }
        }

        /// <summary>
        /// Normalizes YANG text for comparison by removing known-acceptable differences:
        /// - Blank lines (empty line formatting is not preserved)
        /// - yang-version lines (implicitly added, not always written)
        /// - Single-line comments (// ...)
        /// - Cosmetic quotes around non-string values like true, false, digits, identifiers
        /// Remaining lines are trimmed to ignore indentation differences.
        /// </summary>
        private static List<string> NormalizeYangLines(string yangText)
        {
            var lines = yangText.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
            var result = new List<string>();

            foreach (var rawLine in lines)
            {
                // Strip single-line comments outside quotes (simplified — just strip trailing // not in quotes)
                var line = StripTrailingComment(rawLine);

                // Trim whitespace
                line = line.Trim();

                // Skip blank lines
                if (string.IsNullOrEmpty(line))
                    continue;

                // Skip yang-version lines
                if (line.StartsWith("yang-version"))
                    continue;

                // Normalize cosmetic quotes: remove quotes around simple unquoted values
                // e.g., mandatory "true" → mandatory true, config "false" → config false
                // This handles: "true", "false", 'digits', "digits", simple identifiers
                line = Regex.Replace(line, @"([""'])(\w[\w\-\.\+]*)([""']);", "$2;");
                line = Regex.Replace(line, @"([""'])(\w[\w\-\.\+]*)([""'])\s*\{", "$2 {");

                result.Add(line);
            }

            return result;
        }

        /// <summary>
        /// Strips a trailing // comment from a line, respecting quoted strings.
        /// </summary>
        private static string StripTrailingComment(string line)
        {
            bool inDouble = false;
            bool inSingle = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (inDouble)
                {
                    if (c == '\\' && i + 1 < line.Length) { i++; continue; }
                    if (c == '"') inDouble = false;
                }
                else if (inSingle)
                {
                    if (c == '\'') inSingle = false;
                }
                else
                {
                    if (c == '"') inDouble = true;
                    else if (c == '\'') inSingle = true;
                    else if (c == '/' && i + 1 < line.Length && line[i + 1] == '/')
                        return line.Substring(0, i);
                }
            }
            return line;
        }
    }
}