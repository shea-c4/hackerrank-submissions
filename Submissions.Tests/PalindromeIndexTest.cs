using Xunit;

namespace Submissions.Tests;

[Collection(SubmissionRunCollection.Name)]
public class PalindromeIndexTest
{
    [Theory]
    [MemberData(nameof(SubmissionCases.For), "PalindromeIndex", MemberType = typeof(SubmissionCases))]
    public void Matches_expected_output(int caseNumber)
    {
        SubmissionCases.Run(PalindromeIndex.Solution.Main, "PalindromeIndex", caseNumber);
    }
}
