using Xunit;

namespace Submissions.Tests;

[Collection(SubmissionRunCollection.Name)]
public class RansomNoteTest
{
    [Theory]
    [MemberData(nameof(SubmissionCases.For), "RansomNote", MemberType = typeof(SubmissionCases))]
    public void Matches_expected_output(int caseNumber)
    {
        SubmissionCases.Run(RansomNote.Solution.Main, "RansomNote", caseNumber);
    }
}
