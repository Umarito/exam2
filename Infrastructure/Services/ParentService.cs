using Domain;
using Npgsql;
using Dapper;

namespace Infrastructure;

public class ParentService(ApplicationDB_ context) : IParentService
{
    public void AddParent(Parent parent)
    {
        var query = "insert into parents(parent_code,parent_full_name,email,phone) values(@code,@name,@email,@phone)";
        using var conn = context.Connection();
        conn.Execute(query, new {code = parent.ParentCode,name=parent.FullName,email=parent.Email,phone=parent.Phone});
    }
    public string? UpdateParent(int id,string? phone)
    {
        var query = "update parents set phone = @phone where parent_id = @id";
        using var conn = context.Connection();
        var res = conn.Execute(query, new { phone = phone, id = id });
        return res == 0 ? "Can't update parent" : "Parent was updated successfully";
    }
    public string? DeleteParent(int id)
    {
        var query = "delete from parents where parent_id = @id";
        using var conn = context.Connection();
        var res = conn.Execute(query, new { id = id });
        return res == 0 ? "Can't delete parent" : "Parent was deleted successfully";
    }
    public List<Parent> GetAllParents()
    {
        var query = "select * from parents";
        using var conn = context.Connection();
        var res = conn.Query<Parent>(query);
        return res.ToList();
    }
    public Parent? GetParentById(int id)
    {
        var query = "select * from parents where parent_id = @id";
        using var conn = context.Connection();
        var res = conn.QueryFirstOrDefault<Parent>(query, new { id = id });
        return res;
    }
}
