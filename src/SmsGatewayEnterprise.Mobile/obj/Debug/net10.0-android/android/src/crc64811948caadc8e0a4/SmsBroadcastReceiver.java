package crc64811948caadc8e0a4;


public class SmsBroadcastReceiver
	extends android.content.BroadcastReceiver
	implements
		mono.android.IGCUserPeer
{
/** @hide */
	public static final String __md_methods;
	static {
		__md_methods = 
			"n_onReceive:(Landroid/content/Context;Landroid/content/Intent;)V:GetOnReceive_Landroid_content_Context_Landroid_content_Intent_Handler\n" +
			"";
		mono.android.Runtime.register ("SmsGatewayEnterprise.Mobile.Platforms.Android.Receivers.SmsBroadcastReceiver, SmsGatewayEnterprise.Mobile", SmsBroadcastReceiver.class, __md_methods);
	}

	public SmsBroadcastReceiver ()
	{
		super ();
		if (getClass () == SmsBroadcastReceiver.class) {
			mono.android.TypeManager.Activate ("SmsGatewayEnterprise.Mobile.Platforms.Android.Receivers.SmsBroadcastReceiver, SmsGatewayEnterprise.Mobile", "", this, new java.lang.Object[] {  });
		}
	}

	public void onReceive (android.content.Context p0, android.content.Intent p1)
	{
		n_onReceive (p0, p1);
	}

	private native void n_onReceive (android.content.Context p0, android.content.Intent p1);

	private java.util.ArrayList refList;
	public void monodroidAddReference (java.lang.Object obj)
	{
		if (refList == null)
			refList = new java.util.ArrayList ();
		refList.add (obj);
	}

	public void monodroidClearReferences ()
	{
		if (refList != null)
			refList.clear ();
	}
}
