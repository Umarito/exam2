using Domain;
using Npgsql;
using Dapper;

namespace Infrastructure;

public class SchoolService(ApplicationDB_ context) : ISchoolService
{
    public void AddSchool(School school)
    {
        var query = "insert into schools(title,level_count,is_active) values(@t,@l_c,@is_a)";
        using var conn = context.Connection();
        conn.Execute(query, new{t = school.Title,l_c=school.LevelCount,is_a=school.IsActive});
    }
    public string? UpdateSchool(int id,bool isActive)
    {
        var query = "update schools set is_active = @is_a where school_id = @id";
        using var conn = context.Connection();
        var res = conn.Execute(query, new { is_a = isActive, id = id });
        return res == 0 ? "Can't update school" : "School was updated successfully";
    }
    public string? UpdateSchoolTitle(int id,string tit)
    {
        var query = "update schools set title = @a where school_id = @id";
        using var conn = context.Connection();
        var res = conn.Execute(query, new { a=tit, id = id });
        return res == 0 ? "Can't update school" : "School was updated successfully";
    }
    public string? DeleteSchool(int id)
    {
        var query = "delete from schools where school_id = @id";
        using var conn = context.Connection();
        var res = conn.Execute(query, new { id = id });
        return res == 0 ? "Can't delete school" : "School was deleted successfully";
    }
    public List<School> GetAllSchools()
    {
        var query = "select * from schools";
        using var conn = context.Connection();
        var res = conn.Query<School>(query);
        return res.ToList();
    }
    public School? GetSchoolById(int id)
    {
        var query = "select * from schools where school_id = @id";
        using var conn = context.Connection();
        var res = conn.QueryFirstOrDefault<School>(query, new { id = id });
        return res;
    }
}
