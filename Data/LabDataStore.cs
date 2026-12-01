using TheVerificationTrap.Models;
namespace TheVerificationTrap.Data;
public class LabDataStore
{
 public List<User> Users { get; } = []; public List<EmailVerificationToken> VerificationTokens { get; } = []; public List<ForumThread> Threads { get; } = []; public List<ForumReport> Reports { get; } = []; public List<LabProgress> ProgressRecords { get; } = []; public List<LabEvent> Events { get; } = [];
 private int userId=1, tokenId=1, threadId=1, reportId=1, eventId=1;
 public int NextUserId()=>userId++; public int NextTokenId()=>tokenId++; public int NextThreadId()=>threadId++; public int NextReportId()=>reportId++; public int NextEventId()=>eventId++;
 public LabDataStore(IConfiguration c) { Users.Add(new User { Id=NextUserId(), Username=c["Lab:AdminUsername"]??"labadmin", Email=c["Lab:AdminEmail"]??"admin@awarex.test", PasswordHash=BCrypt.Net.BCrypt.HashPassword(c["Lab:AdminPassword"]??"Admin-Local-Only-2026!"), Role="Admin", IsEmailVerified=true }); }
 public User? FindUser(int id)=>Users.FirstOrDefault(x=>x.Id==id);
 public LabProgress GetProgress(int id) { var p=ProgressRecords.FirstOrDefault(x=>x.UserId==id); if(p!=null)return p; p=new LabProgress{UserId=id}; ProgressRecords.Add(p); return p; }
}
