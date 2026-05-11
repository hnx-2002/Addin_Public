using System;

namespace TDRevitEye
{
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
    public class EyeMethodAttribute : Attribute
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Notes { get; set; }

        public EyeMethodAttribute(string name, string description, string notes = "")
        {
            Name = name;
            Description = description;
            Notes = notes;
        }
    }
}
