import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { FormsModule } from '@angular/forms';

type Product = {id:number;name:string;brand:string;description:string;price:number;imageUrl:string;stockQuantity:number};
@Component({
 selector:'app-root', standalone:true, imports:[CommonModule,FormsModule],
 template:`
 <header><a class="logo" href="#">TEST<span>ONE</span></a><nav><a href="#shop">Shop</a><a href="#why">Why Testone</a><a href="#contact">Contact</a></nav><button class="cart" (click)="showCart=!showCart">Cart ({{cartCount}})</button></header>
 <main>
 <section class="hero"><div><p class="eyebrow">FUEL YOUR NEXT LEVEL</p><h1>Stronger starts<br>with <em>better protein.</em></h1><p class="sub">Discover your daily protein essentials. Shop whey protein options for your training routine.</p><a class="primary" href="#shop">Shop whey protein</a></div><div class="hero-art"><div class="orb"></div><div class="pack"><small>TESTONE</small><b>WHEY<br>PROTEIN</b><span>PROTEIN POWDER</span></div></div></section>
 <section id="shop" class="shop"><div class="section-head"><div><p class="eyebrow">THE TESTONE COLLECTION</p><h2>Find your formula.</h2></div><p>Simple choices for your everyday training.</p></div>
 <p class="notice" *ngIf="loading">Loading products…</p><p class="notice" *ngIf="error">{{error}}</p>
 <div class="products"><article class="product" *ngFor="let p of products"><div class="product-image"><img [src]="p.imageUrl || 'https://placehold.co/600x600?text=Testone+Whey'" [alt]="p.name"><span>TESTONE</span></div><p class="brand">{{p.brand}}</p><h3>{{p.name}}</h3><p class="desc">{{p.description}}</p><div class="buy"><strong>₹{{p.price | number:'1.0-2'}}</strong><button (click)="add(p)" [disabled]="p.stockQuantity<1">{{p.stockQuantity>0?'Add to cart':'Sold out'}}</button></div></article></div>
 </section>
 <section id="why" class="why"><p class="eyebrow">YOUR ROUTINE. YOUR GOALS.</p><h2>Make every rep count.</h2><p>Explore protein products and build a routine that works for you. Always check the product label for ingredients, allergens and nutrition information.</p></section>
 <section id="contact" class="contact"><div><p class="eyebrow">NEED A HAND?</p><h2>We're here to help.</h2><p>Questions about products or orders? Message our team on WhatsApp.</p></div><a class="primary" [href]="whatsappUrl" target="_blank" rel="noopener">Chat on WhatsApp</a></section>
 </main><footer><b>TESTONE</b><span>© 2026 Testone. Product details should be verified before sale.</span></footer>
 <div class="overlay" *ngIf="showCart" (click)="showCart=false"><aside class="drawer" (click)="$event.stopPropagation()"><button class="close" (click)="showCart=false">✕</button><h2>Your cart</h2><p *ngIf="!cart.length">Your cart is waiting for something good.</p><div class="cartline" *ngFor="let item of cart"><span>{{item.product.name}} × {{item.qty}}</span><b>₹{{item.product.price*item.qty | number:'1.0-2'}}</b><button (click)="remove(item.product.id)">Remove</button></div><h3 *ngIf="cart.length">Total: ₹{{total | number:'1.0-2'}}</h3>
 <div class="auth" *ngIf="cart.length"><h3>Sign in to place order</h3><input [(ngModel)]="email" placeholder="Email" type="email"><input [(ngModel)]="password" placeholder="Password" type="password"><input *ngIf="registerMode" [(ngModel)]="fullName" placeholder="Full name"><button class="primary" (click)="authenticate()">{{registerMode?'Create account':'Sign in'}}</button><a (click)="registerMode=!registerMode">{{registerMode?'Already registered? Sign in':'New customer? Create account'}}</a><button class="checkout" (click)="checkout()" [disabled]="!token">Place order (payment setup pending)</button><small>{{authMessage}}</small></div></aside></div>
 `})
export class AppComponent implements OnInit {
 private http=inject(HttpClient); products:Product[]=[]; cart:{product:Product,qty:number}[]=[]; loading=true; error=''; showCart=false;
 email='';password='';fullName='';registerMode=false;token='';authMessage='';
 whatsappUrl='https://wa.me/919742177177?text=Hello%20Testone%2C%20I%20have%20a%20question.';
 ngOnInit(){this.http.get<Product[]>('http://localhost:5080/api/products').subscribe({next:p=>{this.products=p;this.loading=false;},error:()=>{this.loading=false;this.error='Could not load products. Start the API and check the database connection.';}});}
 get cartCount(){return this.cart.reduce((s,x)=>s+x.qty,0)} get total(){return this.cart.reduce((s,x)=>s+x.product.price*x.qty,0)}
 add(p:Product){const item=this.cart.find(x=>x.product.id===p.id);if(item)item.qty++;else this.cart.push({product:p,qty:1});this.showCart=true;}
 remove(id:number){this.cart=this.cart.filter(x=>x.product.id!==id)}
 authenticate(){const url=this.registerMode?'/api/auth/register':'/api/auth/login';const body=this.registerMode?{fullName:this.fullName,email:this.email,password:this.password}:{email:this.email,password:this.password};this.http.post<any>('http://localhost:5080'+url,body).subscribe({next:r=>{this.token=r.token;this.authMessage='Signed in successfully.';},error:()=>this.authMessage='Sign-in failed. Check your details.'});}
 checkout(){const headers=new HttpHeaders({Authorization:'Bearer '+this.token});this.http.post<any>('http://localhost:5080/api/orders',{items:this.cart.map(x=>({productId:x.product.id,quantity:x.qty}))},{headers}).subscribe({next:r=>{this.authMessage='Order #'+r.orderId+' created. Online payment is not configured yet.';this.cart=[];},error:()=>this.authMessage='Could not place order. Please try again.'});}
}
