using GoogleMobileAds.Api;
using System;
using UnityEngine;

public class GoogleMobileAdsDemoScript : MonoBehaviour
{
    private BannerView bannerView;

    private InterstitialAd interstitial;
    private bool isInterstitialFailedToLead = false;

    private RewardedInterstitialAd rewardedInterstitialAd;
    private bool isRewardVideoFailedToLeadandDisplay = false;

    private RewardedAd rewardedAd;

    public delegate void VideoWatched(bool status);

    public static event VideoWatched VideoDone;


    void Start()
    {
        RequestRewardedAd();
        //RequestRewardedInterstitialAd();
    }

    // Returns an ad request with custom ad targeting.
    private AdRequest CreateAdRequest() => new AdRequest.Builder().AddExtra("is_designed_for_families", "true").Build();


    #region Banner Ads

    public void RequestBanner()
    {
        //// Clean up banner before reusing
        //if (bannerView != null)
        //    bannerView.Destroy();

        string adUnitId = Levels_Manager.bannerID1;

        // Create a 320x50 banner at the top of the screen.
        bannerView = new BannerView(adUnitId, AdSize.Banner, AdPosition.Bottom);

        // Register for ad events.
        bannerView.OnAdOpening += BannerAdOpened;
        bannerView.OnAdFailedToLoad += BannerAdFailedToLoad;
        bannerView.OnAdLoaded += BannerAdLoaded;
        bannerView.OnAdClosed += BannerAdClosed;

        // Load a banner ad.
        bannerView.LoadAd(CreateAdRequest());
    }


    public void ShowBanner()
    {
        if (bannerView != null)
        {
            bannerView.Show();
        }
    }



    public void HideBanner()
    {
        if (bannerView != null)
        {
            Ads_Script.current.isBannerVisible = false;
            bannerView.Hide();
        }
    }

    /// <summary>
    ///  Banner Callback Handlers Here
    /// </summary>

    #region Banner callback handlers

    public void BannerAdLoaded(object sender, EventArgs args)
    {
        Ads_Script.current.isBannerVisible = true;
        print("BannerdLoaded_1 event received.");
    }
    public void BannerAdFailedToLoad(object sender, AdFailedToLoadEventArgs args)
    {

        print("BannerFailedToReceiveAd event received with message: " + args.LoadAdError);
    }

    public void BannerAdOpened(object sender, EventArgs args)
    {
        print("BannerAdOpened_1 event received");
    }

    public void BannerAdClosed(object sender, EventArgs args)
    {
        print("BannerAdClosed_1 event received");
    }

    #endregion



    #endregion

    #region Interstitial Ads

    public bool IsInterstitialIsReady { get { return interstitial.IsLoaded(); } }

    public void RequestInterstitial()
    {

        string adUnitId = Levels_Manager.interstitialID;

        // Create an interstitial.
        interstitial = new InterstitialAd(adUnitId);

        // Register for ad events.
        interstitial.OnAdOpening += HandleInterstitialOpened;
        interstitial.OnAdFailedToLoad += HandleInterstitialFailedToLoad;
        interstitial.OnAdLoaded += HandleInterstitialLoaded;
        interstitial.OnAdClosed += HandleInterstitialClosed;

        // Load an interstitial ad.
        interstitial.LoadAd(CreateAdRequest());
    }


    public void ShowInterstitial()
    {
        if (IsInterstitialIsReady)
            interstitial.Show();
        else
            print("Interstitial is not ready yet.");
        if (isInterstitialFailedToLead)
        {
            interstitial.Destroy();
            RequestInterstitial();
            isInterstitialFailedToLead = false;
        }
    }
    /// <summary>
    ///  Insterstitial Callback Handlers
    /// </summary>

    #region Interstitial callback handlers

    public void HandleInterstitialLoaded(object sender, EventArgs args)
    {
        print("HandleInterstitialLoaded event received.");
    }

    public void HandleInterstitialFailedToLoad(object sender, AdFailedToLoadEventArgs args)
    {

        isInterstitialFailedToLead = true;
        print("HandleInterstitialFailedToLoad event received with message: " + args.LoadAdError);
    }

    public void HandleInterstitialOpened(object sender, EventArgs args)
    {


        print("HandleInterstitialOpened event received");
    }

    void HandleInterstitialClosing(object sender, EventArgs args)
    {


        print("HandleInterstitialClosing event received");
    }

    public void HandleInterstitialClosed(object sender, EventArgs args)
    {
        print("HandleInterstitialClosed event received");
        interstitial.Destroy();
        RequestInterstitial();

    }

    public void HandleInterstitialLeftApplication(object sender, EventArgs args)
    {
        print("HandleInterstitialLeftApplication event received");
    }

    #endregion

    #endregion

    #region Rewarded Based Video Ads

    public bool IsRewardAdLoaded
    {
        get
        {
            return rewardedAd.IsLoaded();
        }
    }

    public void RequestRewardedAd()
    {

        // Create Instance
        string adUnitId = Levels_Manager.videoID;


        rewardedAd = new RewardedAd(adUnitId);

        rewardedAd.OnAdLoaded += RewardAdLoaded;
        rewardedAd.OnAdFailedToLoad += RewardAdFailedToLoad;
        rewardedAd.OnAdOpening += RewardAdOpened;
        rewardedAd.OnAdFailedToShow += RewardAdFailedToShow;
        rewardedAd.OnUserEarnedReward += RewardUser;
        rewardedAd.OnAdClosed += RewardAdClosed;

        rewardedAd.LoadAd(CreateAdRequest());
    }

    public bool ShowRewardedVideoAd()
    {
        if (rewardedAd == null)
        {

        }
        if (IsRewardAdLoaded)
        {
            rewardedAd.Show();
            return true;
        }
        else
        {
            if (isRewardVideoFailedToLeadandDisplay)
            {
                rewardedAd.Destroy();
                RequestRewardedAd();
                isRewardVideoFailedToLeadandDisplay = false;
            }
            return false;
        }
    }
    #region RewardBasedVideo callback handlers

    public void RewardAdLoaded(object sender, EventArgs args)
    {
        print("HandleRewardBasedVideoLoaded event received.");
    }

    public void RewardAdFailedToLoad(object sender, AdFailedToLoadEventArgs args)
    {
        isRewardVideoFailedToLeadandDisplay = true;
        print("HandleRewardBasedVideoFailedToLoad event received with message: " + args.LoadAdError);
        Toast.current.Show("Ad is not available at the moment");

    }

    public void RewardAdOpened(object sender, EventArgs args)
    {
        print("HandleRewardBasedVideoOpened event received");
    }

    public void RewardAdFailedToShow(object sender, EventArgs args)
    {
        isRewardVideoFailedToLeadandDisplay = true;
        print("HandleRewardBasedVideoStarted event received");
    }

    public void RewardAdClosed(object sender, EventArgs args)
    {
        rewardedAd.Destroy();
        RequestRewardedAd();
        print("HandleRewardBasedVideoClosed event received");
    }

    public void RewardUser(object sender, Reward args)
    {
        if (VideoDone != null)
            VideoDone(true);

        Debug.Log("Rewarded..");
        string type = args.Type;
        double amount = args.Amount;
        print("HandleRewardBasedVideoRewarded event received for " + amount.ToString() + " " +
        type);
    }

    #endregion

    #endregion

    #region Rewarded Based Interstitial Ads

    public bool IsRewardedInterstitialIsReady { get { return rewardedInterstitialAd == null ? false : true; } }

    public void RequestRewardedInterstitialAd()
    {
        string adUnitId = Levels_Manager.interstitialID;
        RewardedInterstitialAd.LoadAd(adUnitId, CreateAdRequest(), rewardedInterstitialAdLoadCallback);
    }

    private void rewardedInterstitialAdLoadCallback(RewardedInterstitialAd ad, AdFailedToLoadEventArgs args)
    {
        rewardedInterstitialAd = null;

        if (ad != null)
        {
            rewardedInterstitialAd = ad;
            rewardedInterstitialAd.OnAdFailedToPresentFullScreenContent += HandleAdFailedToPresent;
            rewardedInterstitialAd.OnAdDidPresentFullScreenContent += HandleAdDidPresent;
            rewardedInterstitialAd.OnAdDidDismissFullScreenContent += HandleAdDidDismiss;
            rewardedInterstitialAd.OnPaidEvent += HandlePaidEvent;
        }
        else
            print("Rewarded Interstitial is not loaded due to :: " + args.LoadAdError);
    }

    public void ShowRewardedInterstitialAd()
    {
        if (IsRewardedInterstitialIsReady)
            rewardedInterstitialAd.Show(userEarnedRewardCallback);
        else
            print("Reward based Interstitial ad is not ready yet.");
    }

    private void userEarnedRewardCallback(Reward reward)
    {
        if (VideoDone != null)
            VideoDone(true);


        Ads_Script.Reward_Interstitial_Shown = true;
        print("Rewarded By InterstitialRewarded");
    }

    #region Rewarded Interstitial Callback Handlers
    private void HandleAdFailedToPresent(object sender, AdErrorEventArgs args)
    {
        print("Rewarded interstitial ad has failed to present.");
    }

    private void HandleAdDidPresent(object sender, EventArgs args)
    {
        Ads_Script.Reward_Interstitial_Shown = true;
        print("Rewarded interstitial ad has presented.");
    }

    private void HandleAdDidDismiss(object sender, EventArgs args)
    {
        if (VideoDone != null)
            VideoDone(false);

        Ads_Script.Reward_Interstitial_Shown = true;
        print("Rewarded interstitial ad has dismissed presentation.");
    }

    private void HandlePaidEvent(object sender, AdValueEventArgs args)
    {
        print("Rewarded interstitial ad has received a paid event.");
    }
    #endregion
    #endregion


}
