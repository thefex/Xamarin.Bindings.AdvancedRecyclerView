using System;
using Android.Runtime;
using AndroidX.RecyclerView.Widget;
using Java.Interop;

namespace Com.H6ah4i.Android.Widget.Advrecyclerview.Adapter
{
    // Metadata.xml removes these two methods from the generated class because the generic VH parameter
    // is not bound with the types the base class needs. The code follows the shape the generator emits.
    public partial class SimpleWrapperAdapter : global::AndroidX.RecyclerView.Widget.RecyclerView.Adapter
    {
        static Delegate cb_onBindViewHolder_Landroidx_recyclerview_widget_RecyclerView_ViewHolder_I;
#pragma warning disable 0169
        static Delegate GetOnBindViewHolder_Landroidx_recyclerview_widget_RecyclerView_ViewHolder_IHandler()
        {
            return cb_onBindViewHolder_Landroidx_recyclerview_widget_RecyclerView_ViewHolder_I ??= new _JniMarshal_PPLI_V(n_OnBindViewHolder_Landroidx_recyclerview_widget_RecyclerView_ViewHolder_I);
        }

        static void n_OnBindViewHolder_Landroidx_recyclerview_widget_RecyclerView_ViewHolder_I(IntPtr jnienv, IntPtr native__this, IntPtr native_p0, int p1)
        {
            unsafe
            {
                global::Java.Interop.JniMarshal.SafeInvokeAction(jnienv, native__this, native_p0, p1, &__n_OnBindViewHolder_Landroidx_recyclerview_widget_RecyclerView_ViewHolder_I);
            }
        }

        private static void __n_OnBindViewHolder_Landroidx_recyclerview_widget_RecyclerView_ViewHolder_I(IntPtr jnienv, IntPtr native__this, IntPtr native_p0, int p1)
        {
            var __this = global::Java.Lang.Object.GetObject<global::Com.H6ah4i.Android.Widget.Advrecyclerview.Adapter.SimpleWrapperAdapter>(jnienv, native__this, JniHandleOwnership.DoNotTransfer);
            var p0 = global::Java.Lang.Object.GetObject<global::Java.Lang.Object>(native_p0, JniHandleOwnership.DoNotTransfer);
            __this.OnBindViewHolder(p0 as RecyclerView.ViewHolder, p1);
        }
#pragma warning restore 0169

        // Metadata.xml XPath method reference: path="/api/package[@name='com.h6ah4i.android.widget.advrecyclerview.adapter']/class[@name='SimpleWrapperAdapter']/method[@name='onBindViewHolder' and count(parameter)=2 and parameter[1][@type='VH'] and parameter[2][@type='int']]"
        [Register("onBindViewHolder", "(Landroidx/recyclerview/widget/RecyclerView$ViewHolder;I)V", "GetOnBindViewHolder_Landroidx_recyclerview_widget_RecyclerView_ViewHolder_IHandler")]
        public override unsafe void OnBindViewHolder(global::AndroidX.RecyclerView.Widget.RecyclerView.ViewHolder p0, int p1)
        {
            const string __id = "onBindViewHolder.(Landroidx/recyclerview/widget/RecyclerView$ViewHolder;I)V";
            try
            {
                JniArgumentValue* __args = stackalloc JniArgumentValue[2];
                __args[0] = new JniArgumentValue((p0 == null) ? IntPtr.Zero : ((global::Java.Lang.Object)p0).Handle);
                __args[1] = new JniArgumentValue(p1);
                _members.InstanceMethods.InvokeVirtualVoidMethod(__id, this, __args);
            }
            finally
            {
                global::System.GC.KeepAlive(p0);
            }
        }

        static Delegate cb_onCreateViewHolder_Landroid_view_ViewGroup_I;
#pragma warning disable 0169
        static Delegate GetOnCreateViewHolder_Landroid_view_ViewGroup_IHandler()
        {
            return cb_onCreateViewHolder_Landroid_view_ViewGroup_I ??= new _JniMarshal_PPLI_L(n_OnCreateViewHolder_Landroid_view_ViewGroup_I);
        }

        static IntPtr n_OnCreateViewHolder_Landroid_view_ViewGroup_I(IntPtr jnienv, IntPtr native__this, IntPtr native_p0, int p1)
        {
            unsafe
            {
                return global::Java.Interop.JniMarshal.SafeInvokeFunc(jnienv, native__this, native_p0, p1, &__n_OnCreateViewHolder_Landroid_view_ViewGroup_I);
            }
        }

        private static IntPtr __n_OnCreateViewHolder_Landroid_view_ViewGroup_I(IntPtr jnienv, IntPtr native__this, IntPtr native_p0, int p1)
        {
            var __this = global::Java.Lang.Object.GetObject<global::Com.H6ah4i.Android.Widget.Advrecyclerview.Adapter.SimpleWrapperAdapter>(jnienv, native__this, JniHandleOwnership.DoNotTransfer);
            var p0 = global::Java.Lang.Object.GetObject<global::Android.Views.ViewGroup>(native_p0, JniHandleOwnership.DoNotTransfer);
            return JNIEnv.ToLocalJniHandle(__this.OnCreateViewHolder(p0, p1));
        }
#pragma warning restore 0169

        // Metadata.xml XPath method reference: path="/api/package[@name='com.h6ah4i.android.widget.advrecyclerview.adapter']/class[@name='SimpleWrapperAdapter']/method[@name='onCreateViewHolder' and count(parameter)=2 and parameter[1][@type='android.view.ViewGroup'] and parameter[2][@type='int']]"
        [Register("onCreateViewHolder", "(Landroid/view/ViewGroup;I)Landroidx/recyclerview/widget/RecyclerView$ViewHolder;", "GetOnCreateViewHolder_Landroid_view_ViewGroup_IHandler")]
        public override unsafe global::AndroidX.RecyclerView.Widget.RecyclerView.ViewHolder OnCreateViewHolder(global::Android.Views.ViewGroup p0, int p1)
        {
            const string __id = "onCreateViewHolder.(Landroid/view/ViewGroup;I)Landroidx/recyclerview/widget/RecyclerView$ViewHolder;";
            try
            {
                JniArgumentValue* __args = stackalloc JniArgumentValue[2];
                __args[0] = new JniArgumentValue((p0 == null) ? IntPtr.Zero : ((global::Java.Lang.Object)p0).Handle);
                __args[1] = new JniArgumentValue(p1);
                var __rm = _members.InstanceMethods.InvokeVirtualObjectMethod(__id, this, __args);
                return global::Java.Lang.Object.GetObject<global::Java.Lang.Object>(__rm.Handle, JniHandleOwnership.TransferLocalRef) as RecyclerView.ViewHolder;
            }
            finally
            {
                global::System.GC.KeepAlive(p0);
            }
        }
    }
}
