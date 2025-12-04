// Models/TestDevice.cs
using System.ComponentModel.DataAnnotations;

namespace LabDashboard.App.Models
{
    /// <summary>
    /// 代表一台实验室的测试设备。
    /// </summary>
    public class TestDevice
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "设备名称不能为空")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(50)]
        public string? ModelNumber { get; set; }

        [StringLength(50)]
        public string? SerialNumber { get; set; }

        [Required]
        [StringLength(50)]
        public string DeviceType { get; set; } = "通用";

        public DeviceStatus Status { get; set; } = DeviceStatus.空闲;

        [StringLength(50)]
        public string? ResponsiblePerson { get; set; }

        public DateTime PurchaseDate { get; set; }

        public DateTime? LastMaintenanceDate { get; set; }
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