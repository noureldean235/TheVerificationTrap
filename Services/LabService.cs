using TheVerificationTrap.Data;
using TheVerificationTrap.Models;
namespace TheVerificationTrap.Services;
public class LabService
{
 private readonly LabDataStore store; public LabService(LabDataStore s)=>store=s;
 public LabProgress Progress(int id)=>store.GetProgress(id);
 public void Record(int id,string stage,string evidence){store.Events.Add(new LabEvent{Id=store.NextEventId(),UserId=id,Stage=stage,EvidenceType=evidence});var p=store.GetProgress(id);if(stage=="email"&&store.FindUser(id)?.IsEmailVerified==true)p.Stage1Completed=true;if(stage=="profile-preview"&&p.Stage1Completed)p.Stage2Completed=true;if(stage=="admin-review"&&p.Stage1Completed&&p.Stage2Completed)p.Stage3Completed=true;p.FinalFlagUnlocked=p.Stage1Completed&&p.Stage2Completed&&p.Stage3Completed;p.UpdatedAt=DateTime.UtcNow;}
}
