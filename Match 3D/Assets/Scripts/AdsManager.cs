//using GoogleMobileAds.Api;
//using UnityEngine;

//public class AdsManager : MonoBehaviour
//{
//    private BannerView bannerAds;
//    private InterstitialAd interstitial;

//    private RewardedAd rewardBasedVideo;


//    public static AdsManager instance;


//    private void Awake()
//    {
//        if (instance == null)
//        {
//            instance = this;
//        }
//        else
//        {
//            Destroy(gameObject);
//            return;
//        }
//    }






//    // Start is called before the first frame update
//    void Start()
//    {
//        MobileAds.Initialize(InitializationStatus => { });
//        this.requestBanner();

//        this.rewardBasedVideo = RewardBasedVideoAd.Instance;
//    }






//    //private AdRequest CreateAdRequest()
//    //{
//    //    return new AdRequest.Builder().Build();
//    //}






//    private void requestBanner()
//    {
//        string adUnitId = "ca-app-pub-3940256099942544/6300978111";
//        this.bannerAds = new BannerView(adUnitId, AdSize.SmartBanner, AdPosition.Bottom);
//        AdRequest request = new AdRequest.Builder().Build();
//        this.bannerAds.LoadAd(request);

//    }






//    public void RequestInterstitial()
//    {
//        string adUnitId = "ca-app-pub-3940256099942544/1033173712";
//        if (this.interstitial != null)
//            this.interstitial.Destroy();

//        this.interstitial = new InterstitialAd(adUnitId);

//        AdRequest request1 = new AdRequest.Builder().Build();

//        this.interstitial.LoadAd(request1);


//    }







//    public void ShowInterstitial()
//    {
//        if (this.interstitial.IsLoaded())
//        {
//            interstitial.Show();
//        }
//        //else
//        //{
//        //    Debug.Log("its not ready yet!");
//        //}
//    }

//    // Update is called once per frame
//    void Update()
//    {

//    }
//}
