using NUnit.Framework;
using YangInterpreter;
using YangInterpreter.Statements;
using YangInterpreter.Statements.BaseStatements;
using System.Collections.Generic;
using System.Linq;
using YangInterpreter.Interpreter;
using System;

namespace InterpreterNUnitTester
{
    public class EnumStatementTester
    {
        YangInterpreterTool InterpreterCorrect;
        [SetUp]
        public void Setup()
        {
            InterpreterCorrect = YangInterpreterTool.Load("TestFiles/EnumStatement/EnumStatementCorrect.yang");
        }

        /// <summary>
        /// Checks if the enum statement is parsed correctly.
        /// </summary>
        [Test]
        public void EnumStatementIsParsedCorrectly()
        {
            var enumerationType = InterpreterCorrect.Root.Descendants("type").Single();
            var elementsOfEnumeration = enumerationType.Elements();
            var enumSubstatements = elementsOfEnumeration.Last().Descendants("").ToList();

            Assert.AreEqual("current", enumSubstatements[0].Argument);
            Assert.AreEqual("7", enumSubstatements[1].Argument);
            Assert.AreEqual("Reference of enum seven.", enumSubstatements[2].Argument);
            Assert.AreEqual("Description of enum seven.", enumSubstatements[3].Argument);
        }

        /// <summary>
        /// Checks if the enum statement can only have one status statement.
        /// </summary>
        [Test]
        public void EnumStatementOverloadOfStatus()
        {
            var enumStatement = InterpreterCorrect.Root.Descendants("type").Single().Descendants("enum").Where(statement => statement.Argument == "seven").First();
            Assert.Throws<ArgumentOutOfRangeException>(() => enumStatement.AddStatement(new StatusStatement("current")));
        }

        /// <summary>
        /// Checks if the enum statement can only have one value statement.
        /// </summary>
        [Test]
        public void EnumStatementOverloadOfValue()
        {
            var enumStatement = InterpreterCorrect.Root.Descendants("type").Single().Descendants("enum").Where(statement => statement.Argument == "seven").First();
            Assert.Throws<ArgumentOutOfRangeException>(() => enumStatement.AddStatement(new ValueStatement("2")));
        }

        /// <summary>
        /// Checks if the enum statement can only have one reference statement.
        /// </summary>
        [Test]
        public void EnumStatementOverloadOfReference()
        {
            var enumStatement = InterpreterCorrect.Root.Descendants("type").Single().Descendants("enum").Where(statement => statement.Argument == "seven").First(); 
            Assert.Throws<ArgumentOutOfRangeException>(() => enumStatement.AddStatement(new ReferenceStatement("some text in reference")));
        }

        /// <summary>
        /// Checks if the enum statement can only have one description statement.
        /// </summary>
        [Test]
        public void EnumStatementOverloadOfDescription()
        {
            var enumStatement = InterpreterCorrect.Root.Descendants("type").Single().Descendants("enum").Where(statement => statement.Argument == "seven").First();
            Assert.Throws<ArgumentOutOfRangeException>(() => enumStatement.AddStatement(new YangInterpreter.Statements.DescriptionStatement("some text in description")));
        }

        /// <summary>
        /// Checks if the enum statement formatted correctly at toString()
        /// </summary>
        [Test]
        public void EnumToStringFormatChecking()
        {
            var enumStatementChildless = InterpreterCorrect.Root.Descendants("type").Single().Descendants("enum").Where(statement => statement.Argument == "one").First();
            var enumStatementWithChildren = InterpreterCorrect.Root.Descendants("type").Single().Descendants("enum").Where(statement => statement.Argument == "seven").First();
            Assert.AreEqual("enum one;", enumStatementChildless.ToString());
            Assert.AreEqual($"enum seven {{{Environment.NewLine}\tstatus current;{Environment.NewLine}\tvalue 7;{Environment.NewLine}\treference \"Reference of enum seven.\";{Environment.NewLine}\tdescription \"Description of enum seven.\";{Environment.NewLine}}}", enumStatementWithChildren.ToString());
        }
    }
}