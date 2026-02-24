namespace knightmoves;

public class ToDo
{
    public string[] MarkAsDone(string[] todos)
    {
        if (todos == null)
        {
            return null;
        }

       
        MarkAsDoneRecursive(todos, 0);

        return todos;
    }


    private void MarkAsDoneRecursive(string[] todos, int index)
    {
     
        if (index >= todos.Length)
        {
            return;
        }

        todos[index] = "done - " + todos[index];

        // Recursive call for the next position
        MarkAsDoneRecursive(todos, index + 1);
    }
}

