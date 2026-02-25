
using Task_Manager.Models;
namespace Task_Manager.Services
{
    public class TaskServices
    {
        private static List<TaskItem> _tasks = new List<TaskItem>
        {
            new TaskItem{ Id=1,Title="Asp.net core learning",IsCompleted=true},
            new TaskItem{ Id=2,Title="Web api learning",IsCompleted=false},
            new TaskItem{ Id=3,Title="Azure learning",IsCompleted=false}
        };
        public List<TaskItem> GetAll()
        {
            return _tasks;
        }
        public TaskItem GetById(int id)
        {
            return _tasks.FirstOrDefault(x => x.Id == id);
        }
        public void Add(TaskItem Task)
        {
            Task.Id=_tasks.Max(x => x.Id)+1;
            _tasks.Add(Task);
        }
        public void Remove(int id)
        {
            var task=_tasks.Where(x=>x.Id==id).FirstOrDefault();
            if (task != null)
            {
                _tasks.Remove(task);
            }
           
        }
    }
}
