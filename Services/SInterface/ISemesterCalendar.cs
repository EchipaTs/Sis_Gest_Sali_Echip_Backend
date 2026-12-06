namespace Sis_Gest_Sali_Echip_Backend.Services.SInterface
{
    public interface ISemesterCalendar
    {
        (DateTime Start, DateTime End) GetRange(string semester);
    }
}