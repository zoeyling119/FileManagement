using System;

public abstract class FileSystemItem
{
    public string Name { get; set; }

    protected FileSystemItem(string name) => Name = name;

    public abstract double GetSize();

    public abstract void Display(string indent, bool isLast);
}