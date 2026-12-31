import { TestBed } from '@angular/core/testing';
import { BrandLogoComponent } from './brand-logo.component';

describe('BrandLogoComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [BrandLogoComponent]
    }).compileComponents();
  });

  it('should create the brand logo component', () => {
    const fixture = TestBed.createComponent(BrandLogoComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });

  it('should render FitTrack name and minimalist pulse SVG icon', () => {
    const fixture = TestBed.createComponent(BrandLogoComponent);
    fixture.detectChanges();

    const compiled = fixture.nativeElement as HTMLElement;
    const text = compiled.textContent?.replace(/\s+/g, '') ?? '';

    expect(text).toContain('FitTrack');
    expect(compiled.querySelector('svg')).not.toBeNull();
    expect(compiled.querySelector('svg path')).not.toBeNull();
  });

  it('should apply compact class when size is sm', () => {
    const fixture = TestBed.createComponent(BrandLogoComponent);
    fixture.componentInstance.size = 'sm';
    fixture.detectChanges();

    const root = fixture.nativeElement.querySelector('.brand-logo') as HTMLElement;
    expect(root.classList.contains('is-compact')).toBe(true);
  });
});
