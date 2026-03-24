#include <WiFi.h>
#include <WebServer.h>

#define  AP_NAME "AP-1"
#define  AP_PASS "c5e126631"
String inputValues = "";

WebServer server(80);

#define CMDS_BUTTON 32
#define THROTTLE_ANALOG 33
#define DMS_3_BUTTON 25
#define DMS_2_BUTTON 26
#define DMS_1_BUTTON 27
#define RWR_POWER_BUTTON 23
#define ENGINE_START_BUTTON 22
#define EPU_POWER_BUTTON 21
#define MAIN_POWER_BUTTON 19
#define SYSTEM_RESET_BUTTON 18

#define MASTER_ARM_BUTTON 17
#define PARKING_BRAKE 16
#define LANDING_GEAR_SWITCH 4

int throttlePosition; 
int rwrPower, engineStart,epuPower, mainPower, cmdsReleaseButton;
int targetManagementSwitch, dms1Button, dms2Button, dms3Button;
int masterArmButton, parkingBrake, landingGear;

void initWiFi(){bj
  WiFi.mode(WIFI_AP);
  WiFi.softAP(AP_NAME, AP_PASS);
}

void sendInputs(){
  getInputs();
  server.send(200,"text/text", inputValues);
  inputValues = "";
}

void initServer(){
  server.on("/inputs", sendInputs);
  server.begin(); 
}

void setup() {
  initWiFi();
  initServer();
  pinMode(RWR_POWER_BUTTON, INPUT_PULLUP);
  pinMode(ENGINE_START_BUTTON, INPUT_PULLUP);
  pinMode(EPU_POWER_BUTTON, INPUT_PULLUP);
  pinMode(MAIN_POWER_BUTTON, INPUT_PULLUP);
  pinMode(SYSTEM_RESET_BUTTON, INPUT_PULLUP);  
  pinMode(CMDS_BUTTON, INPUT_PULLUP);  
  pinMode(DMS_3_BUTTON, INPUT_PULLUP);
  pinMode(DMS_2_BUTTON, INPUT_PULLUP);
  pinMode(DMS_1_BUTTON, INPUT_PULLUP);

  pinMode(MASTER_ARM_BUTTON, INPUT_PULLUP);
  pinMode(PARKING_BRAKE, INPUT_PULLUP);
  pinMode(LANDING_GEAR_SWITCH, INPUT_PULLUP);  
  
}

void loop(){
  server.handleClient();
}

void getInputs() {
  
  throttlePosition = analogRead(THROTTLE_ANALOG);
  rwrPower = digitalRead(RWR_POWER_BUTTON);
  engineStart = digitalRead(ENGINE_START_BUTTON);
  epuPower = digitalRead(EPU_POWER_BUTTON);
  mainPower = digitalRead(MAIN_POWER_BUTTON);

  cmdsReleaseButton = !digitalRead(SYSTEM_RESET_BUTTON);
  targetManagementSwitch = !digitalRead(CMDS_BUTTON);
  dms1Button = !digitalRead(DMS_1_BUTTON);
  dms2Button = !digitalRead(DMS_2_BUTTON);
  dms3Button = !digitalRead(DMS_3_BUTTON);

  masterArmButton = digitalRead(MASTER_ARM_BUTTON);
  parkingBrake = digitalRead(PARKING_BRAKE);
  landingGear = digitalRead(LANDING_GEAR_SWITCH);

  inputValues += throttlePosition+String(":");
  inputValues += rwrPower+String(":");
  inputValues += engineStart+String(":");
  inputValues += epuPower+String(":");
  inputValues += mainPower+String(":");
  inputValues += cmdsReleaseButton+String(":");
  inputValues += targetManagementSwitch+String(":");
  inputValues += dms1Button+String(":");
  inputValues += dms2Button+String(":");
  inputValues += dms3Button+String(":");
  inputValues += masterArmButton+String(":");
  inputValues += parkingBrake+String(":");
  inputValues += landingGear;          
}
