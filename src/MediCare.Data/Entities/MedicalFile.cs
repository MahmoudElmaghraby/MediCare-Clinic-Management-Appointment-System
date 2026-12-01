namespace MediCare.Data.Entities;

/// <summary>
/// One uploaded file attached to a medical record. The file itself lives
/// outside wwwroot (App_Data/uploads locally); only its metadata is here.
/// </summary>
public class MedicalFile : BaseEntity
{
    public int MedicalRecordId { get; set; }

    public MedicalRecord? MedicalRecord { get; set; }

    public string OriginalFileName { get; set; } = string.Empty;

    public string StoredPath { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public long SizeBytes { get; set; }

    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}
