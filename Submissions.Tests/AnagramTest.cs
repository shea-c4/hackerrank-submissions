using Xunit;

namespace Submissions.Tests;

[Collection(SubmissionRunCollection.Name)]
public class AnagramTest
{
    [Theory]
    [MemberData(nameof(SubmissionCases.For), "Anagram", MemberType = typeof(SubmissionCases))]
    public void Matches_expected_output(int caseNumber)
    {
        SubmissionCases.Run(Anagram.Solution.Main, "Anagram", caseNumber);
    }
}
