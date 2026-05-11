using System;

namespace TDRevitHand
{
    [AttributeUsage(AttributeTargets.Method)]
    public class HandMethodAttribute : Attribute
    {
        public string Name { get; }
        public string Description { get; }
        public string Notes { get; }

        public HandMethodAttribute(string name, string description, string notes = null)
        {
            Name = name;
            Description = description;
            Notes = notes;
        }
    }
}