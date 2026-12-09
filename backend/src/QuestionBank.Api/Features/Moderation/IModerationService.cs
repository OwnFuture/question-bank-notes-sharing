using QuestionBank.Api.Common.Paging;

namespace QuestionBank.Api.Features.Moderation;

/// <summary>
/// The contract between the two slices (SRS 9.1): uploads create Pending resources;
/// only the moderation service changes the status and triggers the notifications.
/// </summary>
public interface IModerationService
{
    /// <summary>MOD-01: নিজের দায়িত্বের কোর্সের Pending তালিকা, পুরনোটা আগে। Admin সব কোর্সের দেখে।</summary>
    Task<PagedResult<QueueItemDto>> GetQueueAsync(
        Guid reviewerId, bool isAdmin, int page, int pageSize, CancellationToken ct = default);

    /// <summary>
    /// MOD-02, BR-04, BR-05, BR-10: Pending -> Approved। একই request-এ notification তৈরি হয়
    /// এবং popular:{courseId} cache মুছে যায়।
    /// </summary>
    Task<ReviewResultDto> ApproveAsync(
        Guid resourceId, Guid reviewerId, bool isAdmin, CancellationToken ct = default);

    /// <summary>MOD-02, BR-04: Pending -> Rejected, কারণ বাধ্যতামূলক। আপলোডকারী notification পায়।</summary>
    Task<ReviewResultDto> RejectAsync(
        Guid resourceId, string reason, Guid reviewerId, bool isAdmin, CancellationToken ct = default);

    /// <summary>MOD-03: কনটেন্টের তথ্য সংশোধন।</summary>
    Task<ReviewResultDto> UpdateAsync(
        Guid resourceId, UpdateResourceRequest request, Guid reviewerId, bool isAdmin, CancellationToken ct = default);
}
