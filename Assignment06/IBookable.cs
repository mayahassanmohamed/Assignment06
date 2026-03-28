namespace Assignment06;



public interface IBookable
{
    public bool IsBooked { get; }
    void Book();
    void Cancel();
}