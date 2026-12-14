import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Godkend } from './godkend';

describe('Godkend', () => {
  let component: Godkend;
  let fixture: ComponentFixture<Godkend>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Godkend],
    }).compileComponents();

    fixture = TestBed.createComponent(Godkend);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
