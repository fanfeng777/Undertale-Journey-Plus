if (global.jp_run && global.jp_busy == 0 && global.jp_mode == 0 && movement == 1 && cutscene == 0 && global.interact == 0 && global.inbattle == 0 && !instance_exists(obj_battler))
{
    var jpDX = x - jpX0;
    var jpDY = y - jpY0;
    var jpD = max(abs(jpDX), abs(jpDY));
    if (jpD > 0 && jpD <= 3)
    {
        var jpMore = jpD * (global.jp_mult[global.jp_speed] - 1) + global.jp_step;
        global.jp_step = frac(jpMore);
        for (var jpU = 0; jpU < floor(jpMore); jpU++)
        {
            if (collision_rectangle(bbox_left, bbox_top, bbox_right, bbox_bottom, obj_doorparent, 0, 1) != -4) break;
            if (place_meeting(x,y,obj_solidparent)) break;
            if (place_meeting(x + sign(jpDX), y + sign(jpDY), obj_solidparent)) break;
            x += sign(jpDX);
            y += sign(jpDY);
        }
    }
}
