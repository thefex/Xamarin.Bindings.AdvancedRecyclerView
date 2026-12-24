using System;
using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using MvvmCross.AdvancedRecyclerView.TemplateSelectors;
using MvvmCross.AdvancedRecyclerView.Utils;

namespace MvvmCross.AdvancedRecyclerView
{
    /// <summary>
    /// The classes that layouts name in strings: MvxTemplateSelector, MvxGroupedDataConverter,
    /// MvxGroupExpandController, MvxUniqueItemIdProvider and the MvxSwipeableTemplate attributes.
    /// <para>
    /// A registered class is created without reflection, and the trimmer and NativeAOT keep it. Register classes
    /// once, before the first layout is inflated, for example in Application.OnCreate. The layouts and strings do
    /// not change. A class that is not registered is still looked up with <see cref="Type.GetType(string)"/>.
    /// </para>
    /// </summary>
    public static class MvxAdvancedRecyclerViewTypeRegistry
    {
        private static readonly string ThisAssembly = typeof(MvxAdvancedRecyclerViewTypeRegistry).Assembly.GetName().Name;

        private static readonly ConcurrentDictionary<string, Func<object>> Factories = new(StringComparer.Ordinal);

        static MvxAdvancedRecyclerViewTypeRegistry()
        {
            // The classes of this library that a string can name.
            Register<DefaultMvxGroupExpandController>();
            Register<AccordionMvxGroupExpandController>();
            Register<DefaultSwipeableTemplate>();
            Register<MvxDefaultHeaderFooterTemplateSelector>();
        }

        /// <summary>
        /// Registers a class under its own name, "Namespace.ClassName, AssemblyName".
        /// </summary>
        public static void Register<T>() where T : class, new()
            => Register($"{typeof(T).FullName}, {typeof(T).Assembly.GetName().Name}", static () => new T());

        /// <summary>
        /// Registers what to create for a name, for example when the class has no public parameterless constructor.
        /// The factory runs once for every list that uses the name. A later call for the same name replaces the earlier one.
        /// </summary>
        /// <param name="name">The string that the layout uses, usually "Namespace.ClassName, AssemblyName".</param>
        /// <param name="factory">Creates a new instance.</param>
        public static void Register(string name, Func<object> factory)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            ArgumentNullException.ThrowIfNull(factory);
            Factories[Normalize(name)] = factory;
        }

        /// <summary>
        /// Creates the class that a layout names, or returns null when there is no such class.
        /// </summary>
        /// <exception cref="InvalidOperationException">The class exists, but it can't be created or is not a <typeparamref name="T"/>.</exception>
        internal static T CreateOrNull<T>(string name, string attributeName) where T : class
        {
            if (string.IsNullOrWhiteSpace(name))
                return null;

            if (Factories.TryGetValue(Normalize(name), out var factory))
            {
                var instance = factory();
                return instance as T ?? throw new InvalidOperationException(
                    $"{attributeName}: the factory registered for \"{name}\" returned {instance?.GetType().FullName ?? "null"}, which is not a {typeof(T).Name}.");
            }

            var type = FindType(name);
            if (type == null)
                return null;

            if (!typeof(T).IsAssignableFrom(type))
                throw new InvalidOperationException($"{attributeName}: the class \"{name}\" is not a {typeof(T).Name}.");

            if (type.IsAbstract)
                throw new InvalidOperationException($"{attributeName}: the class \"{name}\" is abstract or an interface, so it can't be created.");

            try
            {
                return (T)Activator.CreateInstance(type);
            }
            catch (MissingMethodException e)
            {
                throw new InvalidOperationException(
                    $"{attributeName}: the class \"{name}\" has no public parameterless constructor, or the trimmer removed it. {HowToRegister}", e);
            }
        }

        /// <summary>
        /// Creates the class that a layout names.
        /// </summary>
        /// <exception cref="InvalidOperationException">There is no such class, it can't be created, or it is not a <typeparamref name="T"/>.</exception>
        internal static T Create<T>(string name, string attributeName) where T : class
            => CreateOrNull<T>(name, attributeName) ?? throw new InvalidOperationException(NotFoundMessage(name, attributeName));

        internal static string NotFoundMessage(string name, string attributeName)
            => $"{attributeName}: the class \"{name}\" was not found. Check that the string has the form \"Namespace.ClassName, AssemblyName\". " +
               $"In a trimmed or NativeAOT build the class may have been removed. {HowToRegister}";

        private const string HowToRegister =
            "To keep it, call MvxAdvancedRecyclerViewTypeRegistry.Register<ClassName>() when the app starts.";

        [UnconditionalSuppressMessage("Trimming", "IL2057", Justification =
            "Only names that the app did not register get here, and the app has to keep those classes itself. " +
            "When the class or its constructor is missing at run time, the caller reports it by name.")]
        [return: DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)]
        private static Type FindType(string name) => Type.GetType(name);

        /// <summary>
        /// "Class, Assembly" without version, culture and key. A name without an assembly means this assembly,
        /// the same as in <see cref="Type.GetType(string)"/>.
        /// </summary>
        private static string Normalize(string name)
        {
            // The commas inside [ ] belong to the arguments of a generic type.
            var depth = 0;
            var comma = -1;
            for (var i = 0; i < name.Length && comma < 0; i++)
            {
                if (name[i] == '[') depth++;
                else if (name[i] == ']') depth--;
                else if (name[i] == ',' && depth == 0) comma = i;
            }

            if (comma < 0)
                return $"{name.Trim()}, {ThisAssembly}";

            return $"{name[..comma].Trim()}, {name[(comma + 1)..].Split(',')[0].Trim()}";
        }
    }
}
