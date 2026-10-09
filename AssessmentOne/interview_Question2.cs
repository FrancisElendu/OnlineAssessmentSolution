using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssessmentOne
{
    internal class interview_Question2
    {
        public static string interviewQuestion2(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return input;
            }

            //input: a2b3c4;
            //output: aabbbcccc;


            string result = "";

            for (int i = 0; i < input.Length - 1; i += 2)
            {

                char letter = input[i];
                int count = input[i + 1];

                result += new string(letter, count);
            }

            //Console.WriteLine(result);

            return result;
        }
    }
}
