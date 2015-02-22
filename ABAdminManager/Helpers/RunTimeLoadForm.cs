#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using AB.Utils.Configuration;

namespace AB.AdminManager.Helpers
{
    public static class ABRunTimeLoadForm
    {
        /// <summary>
        /// Runtime Load a form
        /// </summary>
        /// <param name="assemblyDirectory"></param>
        /// <param name="assemblyBinary"></param>
        /// <param name="assemblyReferences"></param>
        /// <param name="assemblyBinaryConfig"></param>
        /// <param name="assemblyFormName"></param>
        /// <param name="LoadForm"></param>
        public static void RunTimeLoadForm(string assemblyDirectory, string assemblyBinary, string[] assemblyReferences, string assemblyBinaryConfig, string assemblyFormName, Action<Type> LoadForm)
        {
            using (ABAppConfig.UseAppConfig((!String.IsNullOrEmpty(assemblyDirectory) ? assemblyDirectory.Trim() + "\\" : "") + assemblyBinaryConfig.Trim()))
            {
                //change current directory
                if (!String.IsNullOrEmpty(assemblyDirectory))
                    Directory.SetCurrentDirectory(assemblyDirectory);

                //load libraries
                foreach (string dll in assemblyReferences)
                {
                    AssemblyName a = AssemblyName.GetAssemblyName(dll.Trim());
                    if (!AppDomain.CurrentDomain.GetAssemblies().Any(assembly => AssemblyName.ReferenceMatchesDefinition(a, assembly.GetName())))
                    {
                        AppDomain.CurrentDomain.Load(a);
                    }
                }

                //load form
                Type assemblyType = Assembly.LoadFrom(assemblyBinary.Trim()).GetType(assemblyFormName.Trim());
                Form f = (Form)Activator.CreateInstance(assemblyType);
                LoadForm(f.GetType());
            }
        }
    }
}
