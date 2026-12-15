/////////////////////////////////////////////////////////////////////////////////////////////////////
//
// Audiokinetic Wwise generated include file. Do not edit.
//
/////////////////////////////////////////////////////////////////////////////////////////////////////

#ifndef __WWISE_IDS_H__
#define __WWISE_IDS_H__

#include <AK/SoundEngine/Common/AkTypes.h>

namespace AK
{
    namespace EVENTS
    {
        static const AkUniqueID PLAY_AMBIENCE = 278617630U;
        static const AkUniqueID PLAY_DEATH = 1172822028U;
        static const AkUniqueID PLAY_FOOTSTEP = 1602358412U;
        static const AkUniqueID PLAY_GEM_PICKUP = 854025974U;
        static const AkUniqueID PLAY_KEY_PLACE = 2056405891U;
        static const AkUniqueID PLAY_MUSIC_MENU = 1699343283U;
        static const AkUniqueID PLAY_SHADOW_PLACE = 2757316086U;
        static const AkUniqueID PLAY_UI_CLICK = 1749424733U;
        static const AkUniqueID PLAY_UI_CLICK_DISABLED = 1099396976U;
        static const AkUniqueID PLAY_UI_HOVER = 1339559671U;
        static const AkUniqueID PLAY_WIN = 2955987680U;
        static const AkUniqueID SET_RECINTO_ALTAR = 988945195U;
        static const AkUniqueID SET_RECINTO_EXTERIOR = 2332336147U;
        static const AkUniqueID STOP_AMBIENCE = 2477713992U;
        static const AkUniqueID STOP_MUSIC_MENU = 106912753U;
    } // namespace EVENTS

    namespace STATES
    {
        namespace RECINTO
        {
            static const AkUniqueID GROUP = 243029935U;

            namespace STATE
            {
                static const AkUniqueID ALTAR = 338315243U;
                static const AkUniqueID EXTERIOR = 2213992659U;
                static const AkUniqueID NONE = 748895195U;
            } // namespace STATE
        } // namespace RECINTO

    } // namespace STATES

    namespace SWITCHES
    {
        namespace FAUNA
        {
            static const AkUniqueID GROUP = 2271742428U;

            namespace SWITCH
            {
                static const AkUniqueID ACTIVE = 58138747U;
                static const AkUniqueID SILENT = 3160623154U;
            } // namespace SWITCH
        } // namespace FAUNA

        namespace TILE
        {
            static const AkUniqueID GROUP = 2637588553U;

            namespace SWITCH
            {
                static const AkUniqueID GROUND = 2528658256U;
                static const AkUniqueID MUSHROOM = 1941802987U;
                static const AkUniqueID SHADOW = 3140781661U;
            } // namespace SWITCH
        } // namespace TILE

        namespace ZONE
        {
            static const AkUniqueID GROUP = 832057375U;

            namespace SWITCH
            {
                static const AkUniqueID ALTAR = 338315243U;
                static const AkUniqueID FIELD = 514358619U;
            } // namespace SWITCH
        } // namespace ZONE

    } // namespace SWITCHES

    namespace GAME_PARAMETERS
    {
        static const AkUniqueID HOVERSTEP = 537022623U;
        static const AkUniqueID SS_AIR_FEAR = 1351367891U;
        static const AkUniqueID SS_AIR_FREEFALL = 3002758120U;
        static const AkUniqueID SS_AIR_FURY = 1029930033U;
        static const AkUniqueID SS_AIR_MONTH = 2648548617U;
        static const AkUniqueID SS_AIR_PRESENCE = 3847924954U;
        static const AkUniqueID SS_AIR_RPM = 822163944U;
        static const AkUniqueID SS_AIR_SIZE = 3074696722U;
        static const AkUniqueID SS_AIR_STORM = 3715662592U;
        static const AkUniqueID SS_AIR_TIMEOFDAY = 3203397129U;
        static const AkUniqueID SS_AIR_TURBULENCE = 4160247818U;
        static const AkUniqueID SUNEXPOSURE = 2144980322U;
        static const AkUniqueID TURNS = 1557597807U;
    } // namespace GAME_PARAMETERS

    namespace BANKS
    {
        static const AkUniqueID INIT = 1355168291U;
        static const AkUniqueID MUSICBANK = 3017428748U;
        static const AkUniqueID PLAYERBANK = 1420798232U;
        static const AkUniqueID UIBANK = 4290415453U;
    } // namespace BANKS

    namespace BUSSES
    {
        static const AkUniqueID BUS_AMB = 17439960U;
        static const AkUniqueID BUS_MUSIC = 1162281553U;
        static const AkUniqueID BUS_PLAYER = 2597388375U;
        static const AkUniqueID BUS_SFX = 3895923845U;
        static const AkUniqueID BUS_UI = 1746463750U;
        static const AkUniqueID MASTER_AUDIO_BUS = 3803692087U;
    } // namespace BUSSES

    namespace AUX_BUSSES
    {
        static const AkUniqueID AUX_ALTAR = 4257682588U;
    } // namespace AUX_BUSSES

    namespace AUDIO_DEVICES
    {
        static const AkUniqueID NO_OUTPUT = 2317455096U;
        static const AkUniqueID SYSTEM = 3859886410U;
    } // namespace AUDIO_DEVICES

}// namespace AK

#endif // __WWISE_IDS_H__
