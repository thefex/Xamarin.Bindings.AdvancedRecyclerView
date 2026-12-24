using System;
using Android.Content;
using Android.Content.Res;
using Android.Util;
using Microsoft.Extensions.Logging;
using MvvmCross.AdvancedRecyclerView.Data;
using MvvmCross.AdvancedRecyclerView.Data.ItemUniqueIdProvider;
using MvvmCross.AdvancedRecyclerView.TemplateSelectors;
using MvvmCross.AdvancedRecyclerView.Utils;
using MvvmCross.DroidX.RecyclerView.ItemTemplates;
using MvvmCross.Logging;
using MvvmCross.Platforms.Android.Binding.Views;

namespace MvvmCross.AdvancedRecyclerView.Extensions
{
    static class MvxAdvancedRecyclerViewAttributeExtensions
    {
        public static MvxAdvancedRecyclerViewAttributes ParseRecyclerViewAttributes(Context context, IAttributeSet attrs)
            => ReadRecyclerViewItemTemplateSelectorAttributes(context, attrs);

        private static MvxAdvancedRecyclerViewAttributes ReadRecyclerViewItemTemplateSelectorAttributes(Context context, IAttributeSet attrs)
        {            TypedArray typedArray = null;

            string templateSelectorClassName = string.Empty;
            string groupedDataConverterClassName = string.Empty;
            string groupExpandControllerClassName = string.Empty;
            string swipeableTemplateClassName = string.Empty;
            string uniqueItemIdProviderClassName = string.Empty;
            string groupSwipeableTemplateClassName = string.Empty;
            string childSwipeableTemplateClassName = string.Empty;
            
            int headerLayoutId = 0;
            int footerLayoutId = 0;

            try
            {
                typedArray = context.ObtainStyledAttributes(attrs, MvxRecyclerViewGroupId);
                int numberOfStyles = typedArray.IndexCount;

                for (int i = 0; i < numberOfStyles; ++i)
                {
                    var attributeId = typedArray.GetIndex(i);

                    if (attributeId == MvxRecyclerViewGroupExpandController)
                        groupExpandControllerClassName = typedArray.GetString(attributeId);
                    if (attributeId == MvxRecyclerViewItemTemplateSelector)
                        templateSelectorClassName = typedArray.GetString(attributeId);
                    if (attributeId == MvxRecyclerViewHeaderLayoutId)
                        headerLayoutId = typedArray.GetResourceId(attributeId, 0);
                    if (attributeId == MvxRecyclerViewFooterLayoutId)
                        footerLayoutId = typedArray.GetResourceId(attributeId, 0);
                    if (attributeId == MvxRecyclerViewGroupedDataConverter)
                        groupedDataConverterClassName = typedArray.GetString(attributeId);
                    if (attributeId == MvxRecyclerViewSwipeableTemplate)
                        swipeableTemplateClassName = typedArray.GetString(attributeId);
                    if (attributeId == MvxRecyclerViewUniqueItemIdProvider)
                        uniqueItemIdProviderClassName = typedArray.GetString(attributeId);
                    if (attributeId == MvxRecyclerViewGroupSwipeableTemplate)
                        groupSwipeableTemplateClassName = typedArray.GetString(attributeId);
                    if (attributeId == MvxRecyclerViewChildSwipeableTemplate)
                        childSwipeableTemplateClassName = typedArray.GetString(attributeId);
                }
            }
            finally
            {
                typedArray?.Recycle();
            }

            if (string.IsNullOrEmpty(templateSelectorClassName))
                templateSelectorClassName = DefaultTemplateSelectorClassName;
            if (string.IsNullOrEmpty(groupExpandControllerClassName))
                groupExpandControllerClassName = typeof(DefaultMvxGroupExpandController).FullName;

            var templateLayoutId = MvxAttributeHelpers.ReadListItemTemplateId(context, attrs);
            return new MvxAdvancedRecyclerViewAttributes()
            {
                TemplateSelectorClassName = templateSelectorClassName,
                ItemTemplateLayoutId = templateLayoutId,
                FooterLayoutId = footerLayoutId,
                HeaderLayoutId = headerLayoutId,
                GroupedDataConverterClassName = groupedDataConverterClassName,
                GroupExpandControllerClassName = groupExpandControllerClassName,
                SwipeableTemplateClassName = swipeableTemplateClassName,
                UniqueItemIdProviderClassName = uniqueItemIdProviderClassName,
                GroupSwipeableTemplateClassName = groupSwipeableTemplateClassName,
                ChildSwipeableTemplateClassName = childSwipeableTemplateClassName
            };
        }

        public static bool IsGroupingSupported(MvxAdvancedRecyclerViewAttributes attributes)
            => !string.IsNullOrEmpty(attributes.GroupedDataConverterClassName);

        public static bool IsSwipeSupported(MvxAdvancedRecyclerViewAttributes attributes)
            => !string.IsNullOrEmpty(attributes.SwipeableTemplateClassName);

        public static bool IsSwipeForExpandableSupported(MvxAdvancedRecyclerViewAttributes attributes)
            => IsGroupedSwipeSupported(attributes) || IsGroupedChildSwipeSupported(attributes);

        public static bool IsGroupedSwipeSupported(MvxAdvancedRecyclerViewAttributes attributes)
            => !string.IsNullOrEmpty(attributes.GroupSwipeableTemplateClassName);

        public static bool IsGroupedChildSwipeSupported(MvxAdvancedRecyclerViewAttributes attributes)
            => !string.IsNullOrEmpty(attributes.ChildSwipeableTemplateClassName);

        public static MvxExpandableDataConverter BuildMvxGroupedDataConverter(MvxAdvancedRecyclerViewAttributes attributes)
            => Create<MvxExpandableDataConverter>(attributes.GroupedDataConverterClassName, "MvxGroupedDataConverter");

        public static MvxGroupExpandController BuildGroupExpandController(MvxAdvancedRecyclerViewAttributes attributes)
            => Create<MvxGroupExpandController>(attributes.GroupExpandControllerClassName, "MvxGroupExpandController");

        public static MvxSwipeableTemplate BuildSwipeableTemplate(MvxAdvancedRecyclerViewAttributes attributes)
            => Create<MvxSwipeableTemplate>(attributes.SwipeableTemplateClassName, "MvxSwipeableTemplate");

        public static MvxSwipeableTemplate BuildGroupSwipeableTemplate(MvxAdvancedRecyclerViewAttributes attributes)
            => Create<MvxSwipeableTemplate>(attributes.GroupSwipeableTemplateClassName, "MvxGroupSwipeableTemplate");

        public static MvxSwipeableTemplate BuildGroupChildSwipeableTemplate(MvxAdvancedRecyclerViewAttributes attributes)
            => Create<MvxSwipeableTemplate>(attributes.ChildSwipeableTemplateClassName, "MvxChildSwipeableTemplate");

        public static IMvxItemUniqueIdProvider BuildUniqueItemIdProvider(MvxAdvancedRecyclerViewAttributes attributes)
            => Create<IMvxItemUniqueIdProvider>(attributes.UniqueItemIdProviderClassName, "MvxUniqueItemIdProvider");

        public static IMvxTemplateSelector BuildItemTemplateSelector(MvxAdvancedRecyclerViewAttributes attributes)
        {
            const string attributeName = "MvxTemplateSelector";
            var className = attributes.TemplateSelectorClassName;

            var templateSelector = LogErrors(() => attributes.ItemTemplateLayoutId == 0
                ? MvxAdvancedRecyclerViewTypeRegistry.Create<IMvxTemplateSelector>(className, attributeName)
                : MvxAdvancedRecyclerViewTypeRegistry.CreateOrNull<IMvxTemplateSelector>(className, attributeName));

            if (templateSelector == null)
            {
                // The usual case of a list with only MvxItemTemplate. When the layout names a selector too, say that it is not used.
                if (className != DefaultTemplateSelectorClassName)
                    MvxAdvancedRecyclerViewLog.TryGetLogger()?.LogWarning("{Message} MvxItemTemplate is used instead.",
                        MvxAdvancedRecyclerViewTypeRegistry.NotFoundMessage(className, attributeName));

                templateSelector = new MvxDefaultHeaderFooterTemplateSelector(attributes.ItemTemplateLayoutId);
            }

            if (templateSelector is IMvxHeaderTemplate headerTemplate)
                headerTemplate.HeaderLayoutId = attributes.HeaderLayoutId;

            if (templateSelector is IMvxFooterTemplate footerTemplate)
                footerTemplate.FooterLayoutId = attributes.FooterLayoutId;

            return templateSelector;
        }

        private static T Create<T>(string className, string attributeName) where T : class
            => LogErrors(() => MvxAdvancedRecyclerViewTypeRegistry.Create<T>(className, attributeName));

        private static T LogErrors<T>(Func<T> create)
        {
            try
            {
                return create();
            }
            catch (InvalidOperationException e)
            {
                MvxAdvancedRecyclerViewLog.TryGetLogger()?.LogError(e, "{Message}", e.Message);
                throw;
            }
        }

        private static string DefaultTemplateSelectorClassName { get; } = typeof(MvxDefaultTemplateSelector).FullName;

        private static int[] MvxRecyclerViewGroupId { get; } = Resource.Styleable.MvxRecyclerView;
        private static int MvxRecyclerViewItemTemplateSelector { get; } = Resource.Styleable.MvxRecyclerView_MvxTemplateSelector;
        private static int MvxRecyclerViewGroupExpandController { get; } = Resource.Styleable.MvxRecyclerView_MvxGroupExpandController;
        private static int MvxRecyclerViewHeaderLayoutId { get; } = Resource.Styleable.MvxRecyclerView_MvxHeaderLayoutId;
        private static int MvxRecyclerViewFooterLayoutId { get; } = Resource.Styleable.MvxRecyclerView_MvxFooterLayoutId;
        public static int MvxRecyclerViewGroupedDataConverter { get; } = Resource.Styleable.MvxRecyclerView_MvxGroupedDataConverter;
        public static int MvxRecyclerViewSwipeableTemplate { get; } = Resource.Styleable.MvxRecyclerView_MvxSwipeableTemplate;
        public static int MvxRecyclerViewUniqueItemIdProvider { get; } = Resource.Styleable.MvxRecyclerView_MvxUniqueItemIdProvider;
        public static int MvxRecyclerViewGroupSwipeableTemplate { get; } = Resource.Styleable.MvxRecyclerView_MvxGroupSwipeableTemplate;
        public static int MvxRecyclerViewChildSwipeableTemplate { get; } = Resource.Styleable.MvxRecyclerView_MvxChildSwipeableTemplate;
    }
}
