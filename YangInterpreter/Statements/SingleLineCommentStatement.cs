using System;
using System.Collections.Generic;
using System.Xml.Linq;
using YangInterpreter.Statements.BaseStatements;

namespace YangInterpreter.Statements
{
    /// <summary>
    /// Represents a single-line comment (// ...) in a YANG file.
    /// The comment text (without the leading //) is stored as the Argument.
    /// </summary>
    public class SingleLineCommentStatement : ChildlessStatement
    {
        public SingleLineCommentStatement() : base("//comment") { }
        public SingleLineCommentStatement(string commentText) : base("//comment", commentText) { }

        internal override bool IsQuotedValue => false;

        /// <summary>
        /// Outputs the comment as // {text} with proper indentation.
        /// </summary>
        internal override string StatementAsYangString(int IndentationLevel)
        {
            var indent = GetIndentation(IndentationLevel);
            if (string.IsNullOrEmpty(Argument))
                return indent + "//";
            return indent + "// " + Argument;
        }

        internal override string StatementAsYangString()
        {
            return StatementAsYangString(0);
        }

        /// <summary>
        /// Comments are not represented in XML output.
        /// </summary>
        public override XElement[] StatementAsXML()
        {
            return new XElement[0];
        }
    }
}