using UnityEngine;

public class Ads_Script : MonoBehaviour
{

    public GoogleMobileAdsDemoScript ads;

    public static bool Hide_Banner = false;
    public static bool Reward_Interstitial_Shown = false;

    public bool isBannerVisible = false;
    public static Ads_Script current;

    public static bool rewardInterstitalAd = false;

    public static bool RemoveAds
    {
        get
        {
            return System.Convert.ToBoolean(PlayerPrefs.GetInt("removeAds", 0));
        }


    }

    void Start()
    {
        current = this;
        if (!RemoveAds)
        {
            RequestBanner();
            ShowBanner();
            ads.RequestInterstitial();
        }
    }
    void RequestBanner()
    {
        ads.RequestBanner();
    }

    public void HideBanner()
    {
        ads.HideBanner();
    }
    public void ShowBanner()
    {
        ads.ShowBanner();
    }
    public void ShowInterstitialAd()
    {
        if (!RemoveAds)
            ads.ShowInterstitial();
    }

    public bool ShowRewardedVideoAd()
    {

        return ads.ShowRewardedVideoAd();
        //    return true;

        //else if (ads.IsRewardedInterstitialIsReady)
        //{
        //    ads.ShowRewardedInterstitialAd();
        //    return true;
        //}
        //else
        //{
        //    ads.RequestRewardedAd();
        //    ads.RequestRewardedInterstitialAd();
        //    timer = 0f;
        //    return false;
        //}

    }
}
