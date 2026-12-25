using Xunit;

namespace Submissions.Tests;

[Collection(SubmissionRunCollection.Name)]
public class RansomNoteTest
{
    [Theory]
    [MemberData(nameof(SubmissionTestDataRunner.GetTestCases), "RansomNote", MemberType = typeof(SubmissionTestDataRunner))]
    public void Matches_expected_output(int caseNumber)
    {
        SubmissionTestDataRunner.ExecuteTestCase(RansomNote.Solution.Main, "RansomNote", caseNumber);
    }
}
