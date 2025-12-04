using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LabDashboard.App.Models
{
    /// <summary>
    /// 代表一台实验室的测试设备。
    /// </summary>
    public class TestDevice
    {
        [Key] // 主键
        public int Id { get; set; }

        [Required(ErrorMessage = "设备名称不能为空")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(50)]
        public string? ModelNumber { get; set; } // 设备型号，可以为空

        [StringLength(50)]
        public string? SerialNumber { get; set; } // 设备序列号，可以为空

        [Required]
        [StringLength(50)]
        public string DeviceType { get; set; } = "通用"; // 设备类型, 如: 环境测试, 电性能测试, 力学测试

        public DeviceStatus Status { get; set; } = DeviceStatus.空闲;

        [StringLength(50)]
        public string? ResponsiblePerson { get; set; } // 负责人姓名

        public DateTime PurchaseDate { get; set; } // 采购日期

        public DateTime? LastMaintenanceDate { get; set; } // 上次维护日期
    }

    /// <summary>
    /// 设备状态枚举
    /// </summary>
    public enum DeviceStatus
    {
        空闲,
        使用中,
        已预订,
        维护中,
        故障,
        已报废
    }
}