using UnityEngine;
using UnityEngine.UI;

public class CoreWarningsSystem : MonoBehaviour
{
    public Texture EPUIndicatorOn, EPUIndicatorOff;
    public Texture MasterArmIndicatorOn, MasterArmIndicatorOff;
    public Texture LandingGearIndicatorOn, LandingGearIndicatorOff;
    public Texture MainPowerIndicatorOn, MainPowerIndicatorOff;
    public Texture AGMModeIndicator, AAModeIndicator, NAVModeIndicator;
    public Texture NWSIndicatorOn, NWSIndicatorOff;
    public Texture BrakesIndicatorOn, BrakesIndicatorOff;
    public Texture CMDSIndicatorOn, CMDSIndicatorOff; 

    public Renderer EPUIndicator;
    public Renderer MasterArmIndicator;
    public Renderer LandingGearIndicator;
    public Renderer MainPowerIndicator;
    public Renderer AirmodeIndicator;
    public Renderer NWSIndicator;
    public Renderer BrakesIndicator;
    public Renderer CMDSIndicator;
    public Text airModeText;

    public HOTAS hotasInterface;
    private string mode = "";

    // Update is called once per frame
    void Update()
    {
        try{
            
            EPUIndicator.material.mainTexture = hotasInterface.hotasStateInformationParameters[1].Equals("1") ? EPUIndicatorOn : EPUIndicatorOff;   
            MasterArmIndicator.material.mainTexture = hotasInterface.hotasStateInformationParameters[12].Equals("1") ? MasterArmIndicatorOn: MasterArmIndicatorOff;  
            LandingGearIndicator.material.mainTexture = hotasInterface.hotasStateInformationParameters[10].Equals("0") ? LandingGearIndicatorOn : LandingGearIndicatorOff;
            MainPowerIndicator.material.mainTexture = hotasInterface.hotasStateInformationParameters[4].Equals("1") ? MainPowerIndicatorOn : MainPowerIndicatorOff;
            BrakesIndicator.material.mainTexture = hotasInterface.hotasStateInformationParameters[11].Equals("1") ? BrakesIndicatorOn : BrakesIndicatorOff;
            NWSIndicator.material.mainTexture = hotasInterface.hotasStateInformationParameters[2].Equals("1") ? NWSIndicatorOn : NWSIndicatorOff;
            CMDSIndicator.material.mainTexture = hotasInterface.hotasStateInformationParameters[5].Equals("1") ? CMDSIndicatorOn: CMDSIndicatorOff;
            mode = hotasInterface.sideStickControlParameters[6]+hotasInterface.sideStickControlParameters[7];
            AirmodeIndicator.material.mainTexture = mode.Equals("11") ? NAVModeIndicator : mode.Equals("01") ? AGMModeIndicator : mode.Equals("10") ? AAModeIndicator : NAVModeIndicator;
            airModeText.text =  mode.Equals("11") ? "***" : mode.Equals("01") ? "AGM" : mode.Equals("10") ? "AAM" : "***";
        }catch{}
    }
}
