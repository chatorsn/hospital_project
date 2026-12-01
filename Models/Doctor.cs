namespace hospital.Models;

public class Doctor
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Specialization { get; set; } = "";
    public string Cabinet { get; set; } = "";
}