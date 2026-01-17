namespace SavingInterface
{
    // Interface for classes that can display their contents
    public interface IDisplayable
    {
        void Display();

        // Get-only property used as a header symbol for display
        string HeaderSymbol { get; }
    }
}