using System.ComponentModel.DataAnnotations.Schema;
using DeviceService.Enums;

namespace DeviceService.Entities;

public class DeviceEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsOnline { get; set; }
    public DeviceType Type { get; set; } 
    public string CurrentState { get; set; } = string.Empty; 
}