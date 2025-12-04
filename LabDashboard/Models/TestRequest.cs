// Models/TestRequest.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LabDashboard.App.Models
{
    /// <summary>
    /// 代表一个由用户提交的测试申请。
    /// </summary>
    public class TestRequest
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "项目名称不能为空")]
        [StringLength(100)]
        public string ProjectName { get; set; } = string.Empty;

        [Required(ErrorMessage = "测试内容不能为空")]
        [StringLength(500)]
        public string TestContent { get; set; } = string.Empty;

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "样品数量必须大于0")]
        public int SampleQuantity { get; set; } = 1;

        [Required(ErrorMessage = "请选择期望完成日期")]
        public DateTime ExpectedCompletionDate { get; set; }

        public RequestStatus Status { get; set; } = RequestStatus.待处理;

        // --- 提交人信息 ---
        [Required]
        public string RequesterId { get; set; } = string.Empty;

        // 如果使用 Identity，这里应该引用正确的用户类
        // [ForeignKey(nameof(RequesterId))]
        // public virtual ApplicationUser? Requester { get; set; }

        public DateTime SubmittedDate { get; set; } = DateTime.UtcNow;

        // --- 审批与处理信息 ---
        public string? AssignedToId { get; set; }

        // [ForeignKey(nameof(AssignedToId))]
        // public virtual ApplicationUser? AssignedTo { get; set; }

        public DateTime? ApprovedDate { get; set; }

        [StringLength(500)]
        public string? RejectionReason { get; set; }

        [StringLength(500)]
        public string? AttachmentPath { get; set; } // 附件路径
    }

    /// <summary>
    /// 测试申请的状态
    /// </summary>
    public enum RequestStatus
    {
        待处理,
        已批准,
        已驳回,
        已排期,
        测试中,
        已完成
    }
}