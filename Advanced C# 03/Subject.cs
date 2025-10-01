using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_system
{
    internal class Subject
    {

        #region props
        public string SubjectName { get; set; }
        public string SubjectCode { get; set; }
        #endregion

        #region Ctor

        public Subject(string subjectName, string subjectCode)
        {
            SubjectName = subjectName;
            SubjectCode = subjectCode;
        }

        #endregion

        #region Methods

        public override string ToString()
        {
            return $" Subject Name:{SubjectName} \t Subject Code:({SubjectCode})";
        }

        #endregion

    }
}
