namespace WebApplication1.Models;

public class GuessingGame
{
    private int maxGuess;
    public int MaxGuess { get; set; }
    public int Target { get; set; }
    public int lastGuess { get; set; }
    public String message;
    public int countGuess{get; set;} 
    public void GetGuess(int guess)
    {
        lastGuess = guess;   
        if (guess == Target)
        {
            countGuess++;
            message = "You got it!";
        } if (guess > Target)
        {
            countGuess++;
            message = "Too high!";
        } if (guess < Target) 
        {
            countGuess++;
            message = "Too low!";
        }
    }
    
    
}