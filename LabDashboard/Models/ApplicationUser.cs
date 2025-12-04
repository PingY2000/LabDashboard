using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace LabDashboard.App.Models
{
    /// <summary>
    /// 扩展默认的 IdentityUser，添加自定义字段。
    /// </summary>
    public class ApplicationUser : IdentityUser
    {
        [PersonalData] // 标记为个人数据，便于GDPR等合规性处理
        [StringLength(50)]
        public string? FullName { get; set; } // 用户真实姓名

        [PersonalData]
        [StringLength(100)]
        public string? Department { get; set; } // 用户所在部门
    }
}