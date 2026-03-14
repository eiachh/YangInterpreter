using NUnit.Framework;
using System.Linq;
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
    }
}