using System.Text;

namespace AssessmentOne
{
    public static class interview_Question1
    {
        public static string interviewQuestion1(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return input;
            }

            var res = new StringBuilder();

            int cont = 1;

            for (int i = 1; i < input.Length; i++)
            {

                if (input[i] == input[i - 1])
                {
                    cont++;
                }

                else
                {
                    res.Append(cont);
                    res.Append(input[i - 1]);
                    cont = 1;
                }
            }

            // append the last run
            res.Append(cont);
            res.Append(input[input.Length - 1]);

            return res.ToString();
        }
    }
}

