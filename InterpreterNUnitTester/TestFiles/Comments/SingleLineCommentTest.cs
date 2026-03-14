using NUnit.Framework;
using System;
using System.Linq;
using YangInterpreter;
using YangInterpreter.Statements;

namespace InterpreterNUnitTester
{
    public class SingleLineCommentTest
    {
        YangInterpreterTool InterpreterCorrect;
        YangInterpreterTool InterpreterQuotesPreserved;

        [SetUp]
        public void Setup()
        {
            InterpreterCorrect = YangInterpreterTool.Load("TestFiles/Comments/SingleLineCommentCorrect.yang");
            InterpreterQuotesPreserved = YangInterpreterTool.Load("TestFiles/Comments/CommentInsideQuotesPreserved.yang");
        }

        /// <summary>
        /// Verifies that a yang file with single-line comments parses without error.
        /// </summary>
        [Test]
        public void FileWithSingleLineCommentsParsesSuccessfully()
        {
            Assert.IsNotNull(InterpreterCorrect.Root);
            Assert.AreEqual("SingleLineCommentCorrect", InterpreterCorrect.Root.Argument);
        }

        /// <summary>
        /// Verifies that inline comments after statements do not corrupt parsed values.
        /// </summary>
        [Test]
        public void InlineCommentDoesNotCorruptValues()
        {
            var desc = InterpreterCorrect.Root.Elements("description").Single();
            Assert.AreEqual("Module for testing single-line comment stripping", desc.Argument);
        }

        /// <summary>
        /// Verifies that leaf statements are parsed correctly despite surrounding comments.
        /// </summary>
        [Test]
        public void LeafStatementParsedCorrectlyWithComments()
        {
            var leaf = InterpreterCorrect.Root.Descendants("leaf").First(l => l.Argument == "testLeaf");
            // type, description, and the inline comment "comment after leaf description"
            Assert.AreEqual(3, leaf.Elements().Count());
            Assert.AreEqual("A test leaf", leaf.Elements("description").Single().Argument);
        }

        /// <summary>
        /// Verifies that container and its children parse correctly with comments around them.
        /// </summary>
        [Test]
        public void ContainerParsedCorrectlyWithComments()
        {
            var container = InterpreterCorrect.Root.Descendants("container").Single();
            Assert.AreEqual("testContainer", container.Argument);
            var innerLeaf = container.Elements("leaf").Single();
            Assert.AreEqual("innerLeaf", innerLeaf.Argument);
        }

        /// <summary>
        /// Verifies that // inside a double-quoted string is preserved and not treated as a comment.
        /// </summary>
        [Test]
        public void DoubleSlashInsideDoubleQuotesIsPreserved()
        {
            var leaf = InterpreterQuotesPreserved.Root.Descendants("leaf").First(l => l.Argument == "doubleQuoteSlashes");
            var desc = leaf.Elements("description").Single();
            Assert.AreEqual("This has // inside double quotes", desc.Argument);
        }

        /// <summary>
        /// Verifies that // inside a single-quoted string is preserved and not treated as a comment.
        /// </summary>
        [Test]
        public void DoubleSlashInsideSingleQuotesIsPreserved()
        {
            var leaf = InterpreterQuotesPreserved.Root.Descendants("leaf").First(l => l.Argument == "singleQuoteSlashes");
            var desc = leaf.Elements("description").Single();
            Assert.AreEqual("This has // inside single quotes", desc.Argument);
        }

        /// <summary>
        /// Verifies that a URL containing // inside a quoted value is not stripped.
        /// </summary>
        [Test]
        public void UrlInsideQuotedValueIsPreserved()
        {
            var leaf = InterpreterCorrect.Root.Descendants("leaf").First(l => l.Argument == "urlLeaf");
            var desc = leaf.Elements("description").Single();
            Assert.AreEqual("See http://example.com for details", desc.Argument);
        }

        /// <summary>
        /// Verifies that a full-line comment is treated as an empty/skip line.
        /// </summary>
        [Test]
        public void FullLineCommentBeforeModuleParsesCorrectly()
        {
            // If the file parsed at all, the top-level // comment was stripped successfully.
            // The module should have the expected number of direct children:
            // yang-version, namespace, inline-comment, prefix, inline-comment,
            // full-line-comment, description, leaf(testLeaf),
            // comment, container(testContainer), leaf(urlLeaf),
            // comment, leaf(multilineCommentOnOpening),
            // comment, leaf(multilineCommentOnMiddle),
            // comment, leaf(multilineCommentAfterClosing)
            Assert.AreEqual(17, InterpreterCorrect.Root.Elements().Count());
        }

        /// <summary>
        /// Verifies that // on the opening line of a multiline quoted string is preserved as string content.
        /// </summary>
        [Test]
        public void MultilineString_CommentOnOpeningLineIsPreserved()
        {
            var leaf = InterpreterCorrect.Root.Descendants("leaf").First(l => l.Argument == "multilineCommentOnOpening");
            var desc = leaf.Elements("description").Single();
            var NL = Environment.NewLine;
            Assert.AreEqual($"first line has // slashes{NL}middle line is clean{NL}last line is clean", desc.Argument);
        }

        /// <summary>
        /// Verifies that // on a middle line of a multiline quoted string is preserved as string content.
        /// </summary>
        [Test]
        public void MultilineString_CommentOnMiddleLineIsPreserved()
        {
            var leaf = InterpreterCorrect.Root.Descendants("leaf").First(l => l.Argument == "multilineCommentOnMiddle");
            var desc = leaf.Elements("description").Single();
            var NL = Environment.NewLine;
            Assert.AreEqual($"first line is clean{NL}middle line has // slashes{NL}last line is clean", desc.Argument);
        }

        /// <summary>
        /// Verifies that // after the closing quote of a multiline string is stripped as a comment.
        /// </summary>
        [Test]
        public void MultilineString_CommentAfterClosingQuoteIsStripped()
        {
            var leaf = InterpreterCorrect.Root.Descendants("leaf").First(l => l.Argument == "multilineCommentAfterClosing");
            var desc = leaf.Elements("description").Single();
            var NL = Environment.NewLine;
            Assert.AreEqual($"first line is clean{NL}middle line is clean{NL}last line is clean", desc.Argument);
        }

        /// <summary>
        /// Verifies that parsing from text with inline comments works via Parse().
        /// </summary>
        [Test]
        public void ParseFunctionHandlesInlineComments()
        {
            var tool = YangInterpreterTool.Parse(
                "// comment before module\n" +
                "module testMod {\n" +
                "  leaf testLeaf {\n" +
                "    type int8; // inline comment\n" +
                "  }\n" +
                "}");
            Assert.AreEqual("testLeaf", tool.Root.Descendants("leaf").Single().Argument);
        }

        /// <summary>
        /// Verifies that pre-module header comments are captured in ModuleStatement.HeaderComments.
        /// </summary>
        [Test]
        public void HeaderCommentIsCaptured()
        {
            Assert.AreEqual(1, InterpreterCorrect.Root.HeaderComments.Count);
            Assert.AreEqual("Top-level comment before module", InterpreterCorrect.Root.HeaderComments[0].Argument);
        }

        /// <summary>
        /// Verifies that inline comments are stored as SingleLineCommentStatement nodes in the tree.
        /// </summary>
        [Test]
        public void InlineCommentIsStoredAsNode()
        {
            var commentNodes = InterpreterCorrect.Root.Elements()
                .Where(e => e is SingleLineCommentStatement)
                .Cast<SingleLineCommentStatement>()
                .ToList();
            Assert.IsTrue(commentNodes.Count > 0, "Expected at least one comment node in the module");
            Assert.IsTrue(commentNodes.Any(c => c.Argument == "inline comment after value"));
            Assert.IsTrue(commentNodes.Any(c => c.Argument == "comment after prefix"));
            Assert.IsTrue(commentNodes.Any(c => c.Argument == "Full-line comment inside module body"));
        }

        /// <summary>
        /// Verifies that full-line comments inside a block are stored as sibling nodes.
        /// </summary>
        [Test]
        public void FullLineCommentInsideModuleIsStoredAsNode()
        {
            var commentNodes = InterpreterCorrect.Root.Elements()
                .Where(e => e is SingleLineCommentStatement)
                .Cast<SingleLineCommentStatement>()
                .ToList();
            Assert.IsTrue(commentNodes.Any(c => c.Argument == "Comment between statements"));
        }

        /// <summary>
        /// Verifies that comments survive a round-trip through ToString() and re-parsing.
        /// </summary>
        [Test]
        public void CommentsPreservedInRoundTrip()
        {
            var output = InterpreterCorrect.Root.ToString();
            var reparsed = YangInterpreterTool.Parse(output);

            // Header comment should survive
            Assert.AreEqual(1, reparsed.Root.HeaderComments.Count);
            Assert.AreEqual("Top-level comment before module", reparsed.Root.HeaderComments[0].Argument);

            // Inline and full-line comments inside the module should survive
            var commentNodes = reparsed.Root.Elements()
                .Where(e => e is SingleLineCommentStatement)
                .Cast<SingleLineCommentStatement>()
                .ToList();
            Assert.IsTrue(commentNodes.Any(c => c.Argument == "Full-line comment inside module body"));
            Assert.IsTrue(commentNodes.Any(c => c.Argument == "Comment between statements"));
        }
    }
}