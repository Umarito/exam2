namespace Domain;
public interface ISchoolService
{
    public void AddSchool(School school);
    public string? UpdateSchool(int id,bool isActive);
    public string? DeleteSchool(int id);
    public List<School> GetAllSchools();
    public School? GetSchoolById(int id);
}