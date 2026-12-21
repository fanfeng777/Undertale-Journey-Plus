var jpEN = global.jp_en;
var jpAlt = global.jp_keys;
var jpSprint = keyboard_check_pressed(jpAlt ? 82 : 16) || keyboard_check_pressed(116);
var jpTravel = keyboard_check_pressed(jpAlt ? 71 : 84) || keyboard_check_pressed(118);
var jpAuto = keyboard_check_pressed(jpAlt ? 86 : 65) || keyboard_check_pressed(119);
var jpRush = keyboard_check(jpAlt ? 81 : 17) || keyboard_check(120);
var jpOpts = keyboard_check_pressed(117);
// Use the same Windows joystick slot and one-based buttons as control_update.
var jpDevice = 0;
var jpLB = 0;
var jpRB = 0;
var jpView = 0;
var jpMenu = 0;
var jpBlue = 0;
var jpAButton = 0;
var jpBButton = 0;
var jpPadOK = 0;
var jpPadBack = 0;
if (j_ch > 0)
{
    if (joystick_exists(j_ch))
    {
        jpDevice = j_ch;
        jpAButton = joystick_check_button(j_ch,1);
        jpBButton = joystick_check_button(j_ch,2);
        jpLB = joystick_check_button(j_ch,5);
        jpRB = joystick_check_button(j_ch,6);
        jpView = joystick_check_button(j_ch,7);
        jpMenu = joystick_check_button(j_ch,8);
        jpBlue = joystick_check_button(j_ch,3);
    }
}
if (jpDevice > 0 && jpDevice == global.jp_device)
{
    jpPadOK = jpAButton && !global.jp_a;
    jpPadBack = jpBButton && !global.jp_b;
    if (jpLB && !global.jp_lb) jpSprint = 1;
    if (jpView && !global.jp_view) jpTravel = 1;
    if (jpMenu && !global.jp_menu) jpOpts = 1;
    if (jpBlue && !global.jp_x) jpAuto = 1;
    if (jpRB) jpRush = 1;
}
global.jp_device = jpDevice;
global.jp_a = jpAButton;
global.jp_b = jpBButton;
global.jp_lb = jpLB;
global.jp_view = jpView;
global.jp_x = jpBlue;
global.jp_menu = jpMenu;
var jpWorld = instance_exists(obj_mainchara);
if (jpWorld) jpWorld = global.inbattle == 0 && !instance_exists(obj_battler) && !instance_exists(obj_transitioner) && !instance_exists(obj_choicer) && room >= 4 && room <= 263;
var jpDialog = 0;
var jpFree = 0;
if (jpWorld)
{
    jpDialog = (instance_exists(OBJ_WRITER) || instance_exists(OBJ_NOMSCWRITER)) && global.interact != 5 && global.interact != 3;
    if (instance_exists(obj_savepoint))
    {
        if (obj_savepoint.myinteract != 0) jpDialog = 0;
    }
    jpFree = global.interact == 0 && obj_mainchara.movement == 1 && obj_mainchara.cutscene == 0 && !instance_exists(obj_base_writer) && !instance_exists(obj_dialoguer);
}
if (global.jp_current != room)
{
    global.jp_current = room;
    global.jp_mode = 0;
    global.jp_lock = 8;
    global.jp_ticks = 0;
}
if (global.jp_lock > 0) global.jp_lock -= 1;
if (global.jp_busy > 0) global.jp_busy -= 1;
if (global.jp_ticks > 0) global.jp_ticks -= 1;
if (!jpFree) global.jp_mode = 0;
if (global.jp_boot && (room < 4 || (jpFree && global.plot < global.jp_progress)))
{
    global.jp_boot = 0;
    for (var jpReset = 0; jpReset < 32; jpReset++) global.jp_seen[jpReset] = 0;
}
if (jpFree) global.jp_progress = global.plot;
if (jpFree && !global.jp_boot)
{
    global.jp_boot = 1;
    global.jp_notice = jpEN ? "F6 / MENU   Controls" : "F6 / MENU   按键说明";
    global.jp_ticks = 105;
    // Recover a conservative set of route stops on loading a pre-mod save.
    for (var jpK = 0; jpK < 32; jpK++)
    {
        var jpR = global.jp_id[jpK];
        if (room == jpR && instance_exists(obj_savepoint))
        {
            for (var jpH = 0; jpH < jpK; jpH++)
            {
                var jpPrior = global.jp_id[jpH];
                if ((jpPrior < 44) == (room < 44) && (jpPrior >= 244) == (room >= 244))
                {
                    if (jpPrior == 6 || jpPrior == 12 || jpPrior == 18 || jpPrior == 46 || jpPrior == 68 || jpPrior == 83 || jpPrior == 94 || jpPrior == 116 || jpPrior == 139 || jpPrior == 183 || jpPrior == 196 || jpPrior == 210 || jpPrior == 216 || jpPrior == 219 || jpPrior == 246)
                        global.jp_seen[jpH] = 1;
                }
            }
        }
    }
}
if (jpFree && instance_exists(obj_savepoint))
{
    for (var jpAt = 0; jpAt < 32; jpAt++)
    {
        if (global.jp_id[jpAt] == room) global.jp_seen[jpAt] = 1;
    }
}
if ((jpFree || jpDialog) && !global.jp_mode && jpAuto)
{
    global.jp_auto = 1 - global.jp_auto;
    if (global.jp_auto) global.jp_notice = jpEN ? "Auto dialogue  ON" : "自动对话  开";
    else global.jp_notice = jpEN ? "Auto dialogue  OFF" : "自动对话  关";
    global.jp_ticks = 45;
}
global.jp_fast = jpDialog && jpRush;
global.jp_hold = jpDialog && (global.jp_auto || global.jp_fast);
if (global.jp_fast) control_clear(2);
if (jpTravel && !jpOpts && (global.jp_mode == 4 || global.jp_mode == 1)) global.jp_mode = 0;
if (jpFree && !global.jp_busy && !global.jp_mode)
{
    if (jpSprint)
    {
        global.jp_run = 1 - global.jp_run;
        if (global.jp_run) global.jp_notice = (jpEN ? "Run  " : "快走  ") + string(global.jp_mult[global.jp_speed]) + "x";
        else global.jp_notice = jpEN ? "Walk" : "普通行走";
        global.jp_ticks = 42;
    }
    if (jpOpts || jpTravel)
    {
        global.jp_sel = 0;
        global.jp_d0 = 0;
        if (jpOpts) global.jp_mode = 4;
        else
        {
            var jpSafe = global.jp_lock <= 0 && room >= 6 && room <= 260 && !(room >= 38 && room < 46) && !(room >= 110 && room < 114) && !(room >= 130 && room <= 138) && !(room >= 237 && room < 246) && global.flag[17] == 0;
            if (!jpSafe)
            {
                global.jp_notice = jpEN ? "Travel unavailable here" : "这里暂时无法传送";
                global.jp_ticks = 50;
            }
            else
            {
                global.jp_count = 0;
                for (var jpJ = 0; jpJ < 32; jpJ++)
                {
                    var jpTo = global.jp_id[jpJ];
                    var jpAllow = global.jp_seen[jpJ] && jpTo != room && ((jpTo < 44) == (room < 44)) && ((jpTo >= 244) == (room >= 244));
                    if (jpTo >= 216 && jpTo <= 235 && global.flag[493] >= 12 && global.flag[7] == 0) jpAllow = 0;
                    if (jpTo == 131 || jpTo == 110) jpAllow = 0;
                    if (jpAllow)
                    {
                        global.jp_list[global.jp_count] = jpJ;
                        global.jp_count += 1;
                    }
                }
                global.jp_mode = 2;
            }
        }
    }
}
else if (global.jp_mode)
{
    // Keep Xbox A/B consistent inside this menu even if the game swaps their roles.
    var jpOK = jpPadOK || keyboard_check_pressed(13) || keyboard_check_pressed(90);
    var jpBack = jpPadBack || keyboard_check_pressed(8) || keyboard_check_pressed(88) || keyboard_check_pressed(16);
    var jpN = global.jp_mode == 1 ? 6 : max(1,global.jp_count);
    var jpV = (down || keyboard_check_pressed(40) || (jpDevice && j_fd)) - (up || keyboard_check_pressed(38) || (jpDevice && j_fu));
    var jpAxisH = (right || keyboard_check_pressed(39) || (jpDevice && j_fr)) - (left || keyboard_check_pressed(37) || (jpDevice && j_fl));
    var jpDir = jpV != 0 ? jpV : jpAxisH * 2;
    var jpGo = 0;
    if (jpDir == 0 || jpDir != global.jp_d0) global.jp_repeat = 0;
    if (jpDir != 0)
    {
        global.jp_repeat += 1;
        if (global.jp_repeat == 1 || (global.jp_repeat >= 13 && global.jp_repeat mod 4 == 1)) jpGo = jpDir;
    }
    global.jp_d0 = jpDir;
    if (jpOpts || jpTravel) global.jp_mode = 0;
    else if (jpBack)
    {
        if (global.jp_mode == 3) global.jp_mode = 2;
        else if (global.jp_mode == 1) global.jp_mode = 4;
        else global.jp_mode = 0;
    }
    else if (global.jp_mode == 4)
    {
        if (jpOK || keyboard_check_pressed(9))
        {
            global.jp_mode = 1;
            global.jp_d0 = 0;
            global.jp_repeat = 0;
        }
    }
    else if (global.jp_mode == 1 && keyboard_check_pressed(9)) global.jp_mode = 4;
    else if (global.jp_mode == 3)
    {
        if (jpOK)
        {
            var jpDest = global.jp_id[global.jp_list[global.jp_sel]];
            global.jp_mode = 0;
            global.jp_busy = 5;
            global.entrance = 0;
            global.interact = 0;
            room_goto(jpDest);
        }
    }
    else if (abs(jpGo) == 1) global.jp_sel = (global.jp_sel + jpGo + jpN) mod jpN;
    else if (global.jp_mode == 1 && (abs(jpGo) == 2 || jpOK))
    {
        var jpChange = jpGo < 0 ? 2 : 1;
        switch (global.jp_sel)
        {
            case 0: global.jp_speed = (global.jp_speed + jpChange) mod 3; break;
            case 1: global.jp_auto = 1 - global.jp_auto; break;
            case 2: global.jp_wait = (global.jp_wait + jpChange) mod 3; break;
            case 3: global.jp_rate = (global.jp_rate + jpChange) mod 3; break;
            case 4: global.jp_keys = 1 - global.jp_keys; break;
            case 5: if (global.jp_has_zh) global.jp_en = 1 - global.jp_en; break;
        }
    }
    else if (global.jp_mode == 2 && global.jp_count > 0)
    {
        if (abs(jpGo) == 2) global.jp_sel = clamp(global.jp_sel + sign(jpGo)*6,0,jpN-1);
        if (jpOK) global.jp_mode = 3;
    }
    if (global.jp_mode == 0) global.jp_busy = 3;
}
if (global.jp_mode || global.jp_busy)
{
    up = 0;
    down = 0;
    left = 0;
    right = 0;
    control_clear(0);
    control_clear(1);
    control_clear(2);
    global.jp_ticks = 0;
}

