using QuestionBank.Api.Features.Resources;

namespace QuestionBank.Api.Features.Votes;

/// <summary>
/// VOTE-01: Upvote toggle-এর ফলাফল।
/// HasUpvoted true হলে vote দেওয়া হয়েছে, false হলে vote সরানো হয়েছে।
/// </summary>
public sealed record VoteToggleResultDto(
    bool HasUpvoted,
    int UpvoteCount);

/// <summary>
/// VOTE-02, BR-09: Popular resource এবং তার popularity score।
/// Existing ResourceListItemDto-এর তথ্য পুনরায় ব্যবহার করা হয়েছে।
/// </summary>
public sealed record PopularResourceDto(
    ResourceListItemDto Resource,
    int PopularityScore);
