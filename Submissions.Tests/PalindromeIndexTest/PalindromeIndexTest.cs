using Xunit;

namespace Submissions.Tests;

[Collection(SubmissionRunCollection.Name)]
public class PalindromeIndexTest
{
    [Theory]
    [MemberData(nameof(SubmissionTestDataRunner.GetTestCases), "PalindromeIndex", MemberType = typeof(SubmissionTestDataRunner))]
    public void Matches_expected_output(int caseNumber)
    {
        SubmissionTestDataRunner.ExecuteTestCase(PalindromeIndex.Solution.Main, "PalindromeIndex", caseNumber);
    }
}
