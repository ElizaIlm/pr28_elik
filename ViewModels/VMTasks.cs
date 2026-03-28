using Microsoft.EntityFrameworkCore.ChangeTracking;
using praktika28.Classes;
using praktika28.Context;
using praktika28.Models;

namespace praktika28.ViewModels
{
    public class VMTasks : Notification
    {
        public TasksContext taskContext = new TasksContext();

        public ObservableCollectionListSource<Tasks> Tasks { get; set; }
        public VMTasks() => // Получаем данные из контекста данных отсортировав по возрастанию
            Tasks = new ObservableCollectionListSource<Tasks>(taskContext.Tasks.OrderBy(x => x.Done));

        public RealyCommand OnAddTask
        {
            get
            {
                return new RealyCommand(obj => 
                {
                    Tasks NewTask = new Tasks() 
                    {
                        DateExecute = DateTime.Now
                    };
                    Tasks.Add(NewTask); 
                    taskContext.Tasks.Add(NewTask); 
                    taskContext.SaveChanges(); 
                });
            }
        }
    }
}
