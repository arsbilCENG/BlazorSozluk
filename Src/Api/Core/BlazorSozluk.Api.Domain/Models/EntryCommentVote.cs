using BlazorSozluk.Common.ViewModels;

namespace BlazorSozluk.Api.Domain.Models
{
    public class EntryCommentVote:BaseEntity
    {
        public Guid EntryCommetId { get; set; }
        public Guid CreatedById { get; set; }
        public virtual VoteType VoteType { get; set; }
        public virtual EntryComment EntryComment { get; set; }
    }
}