using Domain;
using Npgsql;
using Dapper;
namespace Infrastructure;
public class ClassroomService(ApplicationDB_ context):IClassroomService
{
    public void AddClassroom(Classroom classroom)
    {
        var query = "insert into classrooms(capacity,room_type,description) values(@cap,@r_t,@des)";
        using var conn = context.Connection();
        conn.Execute(query,new{cap = classroom.Capacity,r_t=classroom.RoomType,des=classroom.Description});
    }
    public string? UpdateClassroom(int id,string? des)
    {
        var query = "update classrooms set description = @des where classroom_id = @id ";
        using var conn = context.Connection();
        var res = conn.Execute(query,new{des = des,id=id});
        return res==0?"Can't update classroom":"Class room was updated successfully";
    }
    public string? DeleteClassroom(int id)
    {
        var query = "delete from classrooms where classroom_id = @id ";
        using var conn = context.Connection();
        var res = conn.Execute(query,new{id=id});
        return res==0?"Can't delete classroom":"Classroom was deleted successfully";
    }
    public List<Classroom> GetAllClassrooms()
    {
        var query = "select * from classrooms";
        using var conn = context.Connection();
        var res = conn.Query<Classroom>(query);
        return res.ToList();
    }
    public Classroom? GetClassroomById(int id)
    {        
        var query = "select * from classrooms where id = @id";
        using var conn = context.Connection();
        var res = conn.QueryFirstOrDefault<Classroom>(query,new{id=id});
        return res;
    }
}