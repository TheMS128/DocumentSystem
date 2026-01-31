namespace DocumentSystem.Models;

public class Contract
{
    public int Id { get; set; } 
    public string ContractNumber { get; set; }
    public DateTime Date { get; set; }
    public double Amount { get; set; }
    public string PartyOne { get; set; }
    public string PartyTwo { get; set; }
    public string Description { get; set; }

    public Contract() { }

    public Contract(string contractNumber, DateTime date, double amount, string partyOne, string partyTwo, string description)
    {
        ContractNumber = contractNumber;
        Date = date;
        Amount = amount;
        PartyOne = partyOne;
        PartyTwo = partyTwo;
        Description = description;
    }

    public override string ToString()
    {
        return $"Contract: {ContractNumber}, {Date}, {Amount}, {PartyOne} vs {PartyTwo}";
    }
}