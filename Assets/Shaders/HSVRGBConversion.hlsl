


void GetRGB_float(float3 HueSatVal, out float3 RGB)
{

    
    
    
    // Extract HSV components
    float inHue = fmod(HueSatVal.x, 360.0f);
    if (inHue < 0)
        inHue += 360.0f;

    float inSaturation = clamp(HueSatVal.y, 0.0f, 1.0f);
    float inValue = clamp(HueSatVal.z, 0.0f, 1.0f);

    // Compute chroma, intermediate value, and offset
    float C = inValue * inSaturation;
    float Hprime = inHue / 60.0f; // Hue sector 0..6
    float X = C * (1 - abs(fmod(Hprime, 2.0) - 1.0));
    float m = inValue - C;

    float r1, g1, b1;

    // Use switch to assign based on hue segment
    int hueSegment = (int) floor(Hprime); // 0-5
    switch (hueSegment)
    {
        case 0:
            r1 = C;
            g1 = X;
            b1 = 0;
            break;
        case 1:
            r1 = X;
            g1 = C;
            b1 = 0;
            break;
        case 2:
            r1 = 0;
            g1 = C;
            b1 = X;
            break;
        case 3:
            r1 = 0;
            g1 = X;
            b1 = C;
            break;
        case 4:
            r1 = X;
            g1 = 0;
            b1 = C;
            break;
        case 5:
            r1 = C;
            g1 = 0;
            b1 = X;
            break;
        default:
            r1 = 0;
            g1 = 0;
            b1 = 0;
            break;
    }

    // Add m to match value
    RGB = float3(r1 + m, g1 + m, b1 + m);
}

void GetRGB_half(float3 HueSatVal, out float3 RGB)
{
    // Extract HSV components
    float inHue = fmod(HueSatVal.x, 360.0f);
    if (inHue < 0)
        inHue += 360.0f;

    float inSaturation = clamp(HueSatVal.y, 0.0f, 1.0f);
    float inValue = clamp(HueSatVal.z, 0.0f, 1.0f);

    // Compute chroma, intermediate value, and offset
    float C = inValue * inSaturation;
    float Hprime = inHue / 60.0f; // Hue sector 0..6
    float X = C * (1 - abs(fmod(Hprime, 2) - 1));
    float m = inValue - C;

    float r1, g1, b1;

    // Use switch to assign based on hue segment
    int hueSegment = (int) floor(Hprime); // 0-5
    switch (hueSegment % 6)
    {
        case 0:
            r1 = C;
            g1 = X;
            b1 = 0;
            break;
        case 1:
            r1 = X;
            g1 = C;
            b1 = 0;
            break;
        case 2:
            r1 = 0;
            g1 = C;
            b1 = X;
            break;
        case 3:
            r1 = 0;
            g1 = X;
            b1 = C;
            break;
        case 4:
            r1 = X;
            g1 = 0;
            b1 = C;
            break;
        case 5:
            r1 = C;
            g1 = 0;
            b1 = X;
            break;
        default:
            r1 = 0;
            g1 = 0;
            b1 = 0;
            break;
    }

    // Add m to match value
    RGB = float3(r1 + m, g1 + m, b1 + m);
}
/*
switch(i % 6){
        case 0: 
r = v,
g = t, 
b = p;
break;
        case 1: 
r = q, 
g = v, 
b = p;
break;
        case 2: 
r = p,
g = v,
b = t;
break;
        case 3: r = p, g = q, b =
v;break;
        case 4: r = t, g = p, b =
v;break;
        case 5: r = v, g = p, b =
q;break;
    }
*/