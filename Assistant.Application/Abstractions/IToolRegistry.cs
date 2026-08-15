namespace Assistant.Application.Abstractions;

public interface IToolRegistry
{
    ITool GetRequired(string toolName);
}