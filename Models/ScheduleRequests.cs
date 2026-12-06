namespace Sis_Gest_Sali_Echip_Backend.Models
{
    public record ScheduleImportError(int Line, string Message);

    public record ScheduleImportResult(int Imported, List<ScheduleImportError> Errors);
}