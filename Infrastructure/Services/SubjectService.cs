using Domain;
using Npgsql;
using Dapper;
namespace Infrastructure;

public class SubjectService(ApplicationDB_ context):ISubjectService
{
    public void AddSubject(Subject subject)
    {
        var query="insert into subjects(title,school_id,stage,term,carry_mark) values(@name,@s_id,@stage,@term,@c_m)";
        using var conn=context.Connection();
        conn.Execute(query,new{name=subject.Title,s_id=subject.SchoolId,stage=subject.Stage,term=subject.Term,c_m=subject.CarryMark});
    }
    public string? UpdateSubject(int id,int term)
    {
        var query="update subjects set term=@t where subject_id=@id";
        using var conn=context.Connection();
        var res=conn.Execute(query,new{t=term,id=id});
        return res==0?"Can't update subject":"Subject was updated successfully";
    }
    public string? DeleteSubject(int id)
    {
        var query="delete from subjects where subject_id=@id";
        using var conn=context.Connection();
        var res=conn.Execute(query,new{id=id});
        return res==0?"Can't delete subject":"Subject was deleted successfully";
    }
    public List<Subject> GetAllSubjects()
    {
        var query="select * from subjects";
        using var conn=context.Connection();
        var res=conn.Query<Subject>(query);
        return res.ToList();
    }
    public Subject? GetSubjectById(int id)
    {
        var query="select * from subjects where subject_id=@id";
        using var conn=context.Connection();
        var res=conn.QueryFirstOrDefault<Subject>(query,new{id=id});
        return res;
    }
}
