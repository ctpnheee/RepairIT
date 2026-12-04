namespace RepairIT.RepairService.Exceptions;

public sealed class ReparationDejaClotureeException : Exception
{
    public ReparationDejaClotureeException(int id)
        : base($"La réparation {id} est déjà clôturée.")
    {
    }
}