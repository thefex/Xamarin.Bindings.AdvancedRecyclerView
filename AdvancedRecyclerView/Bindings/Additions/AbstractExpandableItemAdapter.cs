using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Android.App;
using Android.Content;
using Android.Database;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using Object = Java.Lang.Object;

namespace Com.H6ah4i.Android.Widget.Advrecyclerview.Utils
{
    public abstract partial class AbstractExpandableItemAdapter : global::AndroidX.RecyclerView.Widget.RecyclerView.Adapter, global::Com.H6ah4i.Android.Widget.Advrecyclerview.Expandable.IExpandableItemAdapter
    {
        // These methods have to be declared by hand, because the generator does not emit them for this class.
        // Their connectors must point to callbacks in this class, not in IExpandableItemAdapterInvoker: the
        // trimmable type map (NativeAOT) looks for n_* on the type that declares the method. A connector to
        // another type compiles, and then throws MissingMethodException when Java makes the first call.

        static Delegate cb_onCreateChildViewHolder_OnCreateChildViewHolder_Landroid_view_ViewGroup_I_Landroidx_recyclerview_widget_RecyclerView_ViewHolder_;
#pragma warning disable 0169
        static Delegate GetOnCreateChildViewHolder_Landroid_view_ViewGroup_IHandler ()
        {
            return cb_onCreateChildViewHolder_OnCreateChildViewHolder_Landroid_view_ViewGroup_I_Landroidx_recyclerview_widget_RecyclerView_ViewHolder_ ??= new _JniMarshal_PPLI_L (n_OnCreateChildViewHolder_Landroid_view_ViewGroup_I);
        }

        static IntPtr n_OnCreateChildViewHolder_Landroid_view_ViewGroup_I (IntPtr jnienv, IntPtr native__this, IntPtr native_p0, int p1)
        {
            unsafe {
                return global::Java.Interop.JniMarshal.SafeInvokeFunc (jnienv, native__this, native_p0, p1, &__n_OnCreateChildViewHolder_Landroid_view_ViewGroup_I);
            }
        }
        private static IntPtr __n_OnCreateChildViewHolder_Landroid_view_ViewGroup_I (IntPtr jnienv, IntPtr native__this, IntPtr native_p0, int p1)
        {
            var __this = global::Java.Lang.Object.GetObject<global::Com.H6ah4i.Android.Widget.Advrecyclerview.Utils.AbstractExpandableItemAdapter> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
            var p0 = global::Java.Lang.Object.GetObject<global::Android.Views.ViewGroup> (native_p0, JniHandleOwnership.DoNotTransfer);
            IntPtr __ret = JNIEnv.ToLocalJniHandle (__this.OnCreateChildViewHolder (p0, p1));
            return __ret;
        }
#pragma warning restore 0169

        // Metadata.xml XPath method reference: path="/api/package[@name='com.h6ah4i.android.widget.advrecyclerview.expandable']/interface[@name='ExpandableItemAdapter']/method[@name='onCreateChildViewHolder' and count(parameter)=2 and parameter[1][@type='android.view.ViewGroup'] and parameter[2][@type='int']]"
        [Register("onCreateChildViewHolder", "(Landroid/view/ViewGroup;I)Landroidx/recyclerview/widget/RecyclerView$ViewHolder;", "GetOnCreateChildViewHolder_Landroid_view_ViewGroup_IHandler")]
        public abstract global::Java.Lang.Object OnCreateChildViewHolder(global::Android.Views.ViewGroup parent, int viewType);

        static Delegate cb_onCreateGroupViewHolder_OnCreateGroupViewHolder_Landroid_view_ViewGroup_I_Landroidx_recyclerview_widget_RecyclerView_ViewHolder_;
#pragma warning disable 0169
        static Delegate GetOnCreateGroupViewHolder_Landroid_view_ViewGroup_IHandler ()
        {
            return cb_onCreateGroupViewHolder_OnCreateGroupViewHolder_Landroid_view_ViewGroup_I_Landroidx_recyclerview_widget_RecyclerView_ViewHolder_ ??= new _JniMarshal_PPLI_L (n_OnCreateGroupViewHolder_Landroid_view_ViewGroup_I);
        }

        static IntPtr n_OnCreateGroupViewHolder_Landroid_view_ViewGroup_I (IntPtr jnienv, IntPtr native__this, IntPtr native_p0, int p1)
        {
            unsafe {
                return global::Java.Interop.JniMarshal.SafeInvokeFunc (jnienv, native__this, native_p0, p1, &__n_OnCreateGroupViewHolder_Landroid_view_ViewGroup_I);
            }
        }
        private static IntPtr __n_OnCreateGroupViewHolder_Landroid_view_ViewGroup_I (IntPtr jnienv, IntPtr native__this, IntPtr native_p0, int p1)
        {
            var __this = global::Java.Lang.Object.GetObject<global::Com.H6ah4i.Android.Widget.Advrecyclerview.Utils.AbstractExpandableItemAdapter> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
            var p0 = global::Java.Lang.Object.GetObject<global::Android.Views.ViewGroup> (native_p0, JniHandleOwnership.DoNotTransfer);
            IntPtr __ret = JNIEnv.ToLocalJniHandle (__this.OnCreateGroupViewHolder (p0, p1));
            return __ret;
        }
#pragma warning restore 0169

        // Metadata.xml XPath method reference: path="/api/package[@name='com.h6ah4i.android.widget.advrecyclerview.expandable']/interface[@name='ExpandableItemAdapter']/method[@name='onCreateGroupViewHolder' and count(parameter)=2 and parameter[1][@type='android.view.ViewGroup'] and parameter[2][@type='int']]"
        [Register("onCreateGroupViewHolder", "(Landroid/view/ViewGroup;I)Landroidx/recyclerview/widget/RecyclerView$ViewHolder;", "GetOnCreateGroupViewHolder_Landroid_view_ViewGroup_IHandler")]
        public abstract global::Java.Lang.Object OnCreateGroupViewHolder(global::Android.Views.ViewGroup parent, int viewType);

        static Delegate cb_onBindChildViewHolder_OnBindChildViewHolder_Landroidx_recyclerview_widget_RecyclerView_ViewHolder_III_V;
#pragma warning disable 0169
        static Delegate GetOnBindChildViewHolder_Landroidx_recyclerview_widget_RecyclerView_ViewHolder_IIIHandler ()
        {
            return cb_onBindChildViewHolder_OnBindChildViewHolder_Landroidx_recyclerview_widget_RecyclerView_ViewHolder_III_V ??= new _JniMarshal_PPLIII_V (n_OnBindChildViewHolder_Landroidx_recyclerview_widget_RecyclerView_ViewHolder_III);
        }

        static void n_OnBindChildViewHolder_Landroidx_recyclerview_widget_RecyclerView_ViewHolder_III (IntPtr jnienv, IntPtr native__this, IntPtr native_p0, int p1, int p2, int p3)
        {
            unsafe {
                global::Java.Interop.JniMarshal.SafeInvokeAction (jnienv, native__this, native_p0, p1, p2, p3, &__n_OnBindChildViewHolder_Landroidx_recyclerview_widget_RecyclerView_ViewHolder_III);
            }
        }
        private static void __n_OnBindChildViewHolder_Landroidx_recyclerview_widget_RecyclerView_ViewHolder_III (IntPtr jnienv, IntPtr native__this, IntPtr native_p0, int p1, int p2, int p3)
        {
            var __this = global::Java.Lang.Object.GetObject<global::Com.H6ah4i.Android.Widget.Advrecyclerview.Utils.AbstractExpandableItemAdapter> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
            var p0 = global::Java.Lang.Object.GetObject<global::Java.Lang.Object> (native_p0, JniHandleOwnership.DoNotTransfer);
            __this.OnBindChildViewHolder (p0, p1, p2, p3);
        }
#pragma warning restore 0169

        // Metadata.xml XPath method reference: path="/api/package[@name='com.h6ah4i.android.widget.advrecyclerview.expandable']/interface[@name='ExpandableItemAdapter']/method[@name='onBindChildViewHolder' and count(parameter)=4 and parameter[1][@type='CVH'] and parameter[2][@type='int'] and parameter[3][@type='int'] and parameter[4][@type='int']]"
        [Register("onBindChildViewHolder", "(Landroidx/recyclerview/widget/RecyclerView$ViewHolder;III)V", "GetOnBindChildViewHolder_Landroidx_recyclerview_widget_RecyclerView_ViewHolder_IIIHandler")]
        public abstract void OnBindChildViewHolder(global::Java.Lang.Object viewHolder, int groupPosition, int childPosition, int viewType);

        static Delegate cb_onBindGroupViewHolder_OnBindGroupViewHolder_Landroidx_recyclerview_widget_RecyclerView_ViewHolder_II_V;
#pragma warning disable 0169
        static Delegate GetOnBindGroupViewHolder_Landroidx_recyclerview_widget_RecyclerView_ViewHolder_IIHandler ()
        {
            return cb_onBindGroupViewHolder_OnBindGroupViewHolder_Landroidx_recyclerview_widget_RecyclerView_ViewHolder_II_V ??= new _JniMarshal_PPLII_V (n_OnBindGroupViewHolder_Landroidx_recyclerview_widget_RecyclerView_ViewHolder_II);
        }

        static void n_OnBindGroupViewHolder_Landroidx_recyclerview_widget_RecyclerView_ViewHolder_II (IntPtr jnienv, IntPtr native__this, IntPtr native_p0, int p1, int p2)
        {
            unsafe {
                global::Java.Interop.JniMarshal.SafeInvokeAction (jnienv, native__this, native_p0, p1, p2, &__n_OnBindGroupViewHolder_Landroidx_recyclerview_widget_RecyclerView_ViewHolder_II);
            }
        }
        private static void __n_OnBindGroupViewHolder_Landroidx_recyclerview_widget_RecyclerView_ViewHolder_II (IntPtr jnienv, IntPtr native__this, IntPtr native_p0, int p1, int p2)
        {
            var __this = global::Java.Lang.Object.GetObject<global::Com.H6ah4i.Android.Widget.Advrecyclerview.Utils.AbstractExpandableItemAdapter> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
            var p0 = global::Java.Lang.Object.GetObject<global::Java.Lang.Object> (native_p0, JniHandleOwnership.DoNotTransfer);
            __this.OnBindGroupViewHolder (p0, p1, p2);
        }
#pragma warning restore 0169

        // Metadata.xml XPath method reference: path="/api/package[@name='com.h6ah4i.android.widget.advrecyclerview.expandable']/interface[@name='ExpandableItemAdapter']/method[@name='onBindGroupViewHolder' and count(parameter)=3 and parameter[1][@type='GVH'] and parameter[2][@type='int'] and parameter[3][@type='int']]"
        [Register("onBindGroupViewHolder", "(Landroidx/recyclerview/widget/RecyclerView$ViewHolder;II)V", "GetOnBindGroupViewHolder_Landroidx_recyclerview_widget_RecyclerView_ViewHolder_IIHandler")]
        public abstract void OnBindGroupViewHolder(global::Java.Lang.Object viewHolder, int groupPosition, int viewType);

        static Delegate cb_onCheckCanExpandOrCollapseGroup_OnCheckCanExpandOrCollapseGroup_Landroidx_recyclerview_widget_RecyclerView_ViewHolder_IIIZ_Z;
#pragma warning disable 0169
        static Delegate GetOnCheckCanExpandOrCollapseGroup_Landroidx_recyclerview_widget_RecyclerView_ViewHolder_IIIZHandler ()
        {
            return cb_onCheckCanExpandOrCollapseGroup_OnCheckCanExpandOrCollapseGroup_Landroidx_recyclerview_widget_RecyclerView_ViewHolder_IIIZ_Z ??= new _JniMarshal_PPLIIIB_B (n_OnCheckCanExpandOrCollapseGroup_Landroidx_recyclerview_widget_RecyclerView_ViewHolder_IIIZ);
        }

        static sbyte n_OnCheckCanExpandOrCollapseGroup_Landroidx_recyclerview_widget_RecyclerView_ViewHolder_IIIZ (IntPtr jnienv, IntPtr native__this, IntPtr native_p0, int p1, int p2, int p3, sbyte native_p4)
        {
            unsafe {
                return global::Java.Interop.JniMarshal.SafeInvokeFunc (jnienv, native__this, native_p0, p1, p2, p3, native_p4, &__n_OnCheckCanExpandOrCollapseGroup_Landroidx_recyclerview_widget_RecyclerView_ViewHolder_IIIZ);
            }
        }
        private static sbyte __n_OnCheckCanExpandOrCollapseGroup_Landroidx_recyclerview_widget_RecyclerView_ViewHolder_IIIZ (IntPtr jnienv, IntPtr native__this, IntPtr native_p0, int p1, int p2, int p3, sbyte native_p4)
        {
            var __this = global::Java.Lang.Object.GetObject<global::Com.H6ah4i.Android.Widget.Advrecyclerview.Utils.AbstractExpandableItemAdapter> (jnienv, native__this, JniHandleOwnership.DoNotTransfer);
            var p0 = global::Java.Lang.Object.GetObject<global::Java.Lang.Object> (native_p0, JniHandleOwnership.DoNotTransfer);
            var p4 = native_p4 != 0;
            sbyte __ret = __this.OnCheckCanExpandOrCollapseGroup (p0, p1, p2, p3, p4) ? (sbyte)1 : (sbyte)0;
            return __ret;
        }
#pragma warning restore 0169

        // Metadata.xml XPath method reference: path="/api/package[@name='com.h6ah4i.android.widget.advrecyclerview.expandable']/interface[@name='ExpandableItemAdapter']/method[@name='onCheckCanExpandOrCollapseGroup' and count(parameter)=5 and parameter[1][@type='GVH'] and parameter[2][@type='int'] and parameter[3][@type='int'] and parameter[4][@type='int'] and parameter[5][@type='boolean']]"
        [Register("onCheckCanExpandOrCollapseGroup", "(Landroidx/recyclerview/widget/RecyclerView$ViewHolder;IIIZ)Z", "GetOnCheckCanExpandOrCollapseGroup_Landroidx_recyclerview_widget_RecyclerView_ViewHolder_IIIZHandler")]
        public abstract bool OnCheckCanExpandOrCollapseGroup(global::Java.Lang.Object holder, int groupPosition, int x, int y, bool expand);
    }

   
}